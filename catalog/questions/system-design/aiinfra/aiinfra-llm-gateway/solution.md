## The question {#question}

A company uses several language models. Some are sold by other companies, and one runs in house. Each product team has wired them up in its own way. Build a gateway that stands in front of all of them. Teams call one address, answers keep coming when a provider is slow or down, every team is billed for what it used, and no team spends past its limit.

{{figure: question}}

We'll follow one call. Copperline sells furniture online, and its Orders team runs an assistant that answers customers. On Friday the first, at 19:05, Ines asks it to move her sofa's delivery to Tuesday. It's her fifth message, two minutes after her fourth.

Copperline buys large models from two providers, Alder and Birch. Another team inside runs a small model, House Small.

At 19:00 the same evening, a job of the Reviews team hits a bug. It sends one long prompt over and over, each time with the current time at the top. Nobody at Reviews looks until Monday at 9:00.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many calls, and how long are they? | About {{calls_per_day}} from a couple of hundred teams. The busiest hour is {{peak_factor}} the average. An average call has {{prompt_tokens}} of prompt and {{answer_tokens}} of answer. |
| Which models can we use, and what do they cost? | For a million tokens, Alder's large model takes {{alder_in}} for prompts and {{alder_out}} for answers. Birch's takes {{birch_in}} and {{birch_out}}. House Small costs {{small_price}} of Alder's prices. About {{large_share}} of calls need a large model. |
| Do providers limit how much we send? | Yes. Our account with each has a limit: {{account_quota}} of prompt, for the whole company, in their own tokens. Past that they refuse us. |
| What wait do users notice? | The wait for the first word. Aim for {{first_target_s}}. A healthy large model takes about {{first_token_s}}. |
| If one provider fails, may another model answer? | Each product says. Most don't mind. Some have tuned their prompts to one model, and would rather get an error. |
| How are teams billed? | Finance gets one invoice from each provider. The teams' bills must add up to it. |
| What happens when a team has spent its budget? | It must not spend more. What happens on the way there is the team's choice. |
| May every team's text go to every provider? | No. Some teams' text must stay inside the company. |

A **token** is a piece of a word, the unit a model reads and writes. The **prompt** is everything we send, and the **answer** is what comes back, a token at a time.

So we build one address for every team. It sends each call to a model that can do it, that the team may use, and that costs least. It counts what each team used, and holds each team to its budget and to its part of the shared accounts.

How well? For most calls of average length, the first word comes within {{first_target_s}}, even when the first provider we try is silent. An answer never mixes two models unless the product asked. And no team passes its budget, whichever machine its calls land on.

We leave out running the models. To the gateway, House Small is one more provider. We also leave out selling models to outside developers, checking what a model says, and running the tools it asks for.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{large_call}} for one call.** That's what a call like Ines's costs on Alder. The prompt is half of it and the answer the other half, so both have to be counted.

{{figure: one-call-price}}

**{{all_large_day}} a day.** That's the bill if every call goes to Alder. So choosing a model comes before anything else.

**{{first_target_s}} to the first word.** This says how long we may wait on a silent provider and still have time for another one.

**{{peak_streams}} open at once.** An answer takes seconds to arrive, and its connection stays open all that time. A gateway machine is limited by open answers, not by calls a second.

{{all-numbers}}

## Step 1: Put one address in front of every model {#front}

Orders wrote its own code for Alder, with Alder's key in it. So did dozens of other teams. When Alder changes something, all of them have to fix it. And finance sees one invoice that nobody can split.

> Think first: Dozens of teams each call the providers in their own way. What do we put between them, and what does it have to know?

Put one service between the teams and the models. A team sends every call to it in one shape, with a key of its own. The key, a secret string, says which team is calling. Only the gateway holds the providers' keys.

Each provider wants calls in a shape of its own. So the gateway has an **adapter** for each one, a small piece of code that turns our shape into theirs.

{{figure: one-address}}

That picture is the whole happy path:

1. Check the team's key.
2. Choose a model. For now, that means "always Alder".
3. Call it, with the company's key.
4. Pass each token on as it arrives.
5. Write down the cost.

An average answer stays open for {{stream_s}}, so {{peak_streams}} are open at once in the busiest hour. A machine holds {{instance_streams}}, and we plan it {{plan_use}} full, so we run {{instances}}.

The rest is room for when a machine dies, or when a slow provider keeps answers open longer.

A load balancer, which spreads calls over machines, picks one for each call. The machines keep nothing that must outlive a call, so any of them will do.

The cost: every model call in the company passes through this one service. If it stops, every assistant stops. So it does little of its own.

It works on a good day. Now we break it, one move at a time. First: "always Alder" is expensive.

## Step 2: Let each call say what it needs {#needs}

If every call goes to Alder, a day costs {{all_large_day}}. But only {{large_share}} of calls need a large model. With the rest on House Small, the same day costs {{by_need_day}}.

> Think first: Not every call needs the largest model. How does the gateway know which model may answer this one?

Let the call say so. A team no longer names a model. Its call says what it needs: large or small, how long the prompt is, whether the model must call tools. Tools are actions our own programs do for a model, such as changing a delivery.

The gateway keeps a model catalog, a list of every model with what it can do and what it costs. It crosses out every model that can't do the call. What is left may answer. This is **model routing**: choosing a model for each call by what the call needs.

{{figure: cross-out}}

Ines's call needs a large model that can call tools. House Small is crossed out, and Alder and Birch stay.

A minute earlier, Orders asked for a summary of her chat, for a person who may take over. That call is about as long, but a small model will do. House Small does it for {{small_call}}, where Alder would take {{large_call}}.

| Option | Verdict |
|---|---|
| Every call to the best model | Works at a cost: the answers are good, and the day costs more than twice as much |
| The team picks one model for all its calls | Works at a cost: the team's hardest call decides the price of its easiest |
| A small model reads each call and guesses what it needs | Works at a cost: one more wait, and one more thing that can guess wrong. Useful when a product can't say |
| Each call says what it needs, and rules cross models out | Our pick |

A product that has tuned its prompt to one model may still name it. Then it gets that model or an error.

The cost is trust. A hard call marked small gets a weak answer, and nothing here would show it. Go deeper checks a sample. A later step asks who may see a team's text.

Two models are left for Ines's call. Birch's price list is lower.

## Step 3: Price the call, not the token {#price}

Birch asks {{birch_in}} for a million prompt tokens, and Alder {{alder_in}}. Birch looks cheaper. Yet Ines's call costs {{birch_call}} on Birch and {{large_call}} on Alder.

{{figure: two-price-lists@list}}

> Think first: Two models can do Ines's call, and Birch's price for a token is lower. Which one is cheaper?

Each provider cuts words into tokens in its own way, with its own **tokenizer**, the program that does the cutting. Where Alder makes a hundred tokens from our text, Birch makes {{birch_count}}. So a price for a token compares two different units.

{{figure: two-price-lists}}

Price the whole call instead. For each model that is left, take the prompt in that model's tokens, plus the answer this team usually gets, at that model's prices. Then pick the cheapest.

Ines's prompt is {{prompt_tokens}} by our count and {{birch_prompt}} by Birch's. Her answer grows in the same way. So Birch ends up {{birch_gap}} dearer.

Where do the counts come from? Alder publishes its tokenizer, so we run it ourselves, and that is our own count too. House Small counts the same way. Birch doesn't publish one, so we keep a ratio: the tokens Birch reported for recent calls, against ours for the same calls. Code and other languages get ratios of their own.

Measured over many calls, a ratio is good to about three in a hundred. Birch's call is about eight in a hundred dearer, so the order is safe. When two prices are closer than the ratio's error, the quicker model wins.

The cost is that this is an estimate. The ratio drifts when a provider changes its model, and nobody knows the answer's length yet. It only has to rank models. Bills never use it.

Alder wins this call. But Alder read most of this prompt two minutes ago, and we haven't counted that.

## Step 4: Send a chat back to the model that read it {#stay}

Each message sends the whole chat again. So {{cached_tokens}} of Ines's {{prompt_tokens}} went to Alder with her fourth message, and Alder still holds them.

> Think first: Ines's fifth message carries her first four again. Does it matter which provider gets it?

A provider keeps what it has just read for about {{cache_minutes}} after its last use. For tokens it still holds, it charges {{cached_price}} of the price, and the answer starts sooner, since there is less to read. This is **prompt caching**. Some also charge a little for keeping the text, and that goes in our price too.

{{figure: fifth-message}}

The discount saves {{warm_saving}} on this call, far more than the {{birch_gap}} between the providers. On Alder, Ines's call now costs {{warm_call}}. On Birch it's still {{birch_call}}. She stays on Alder.

So the gateway remembers where each chat was last answered. We call that note a pin. It is filed under the team and the chat's id, which the product sends with each call. It lapses when the provider's copy would.

The pinned model is priced with its discount, and the others without. A chat moves only when moving is really cheaper, or when its model is crossed out.

Pins live in a store in memory that all gateway machines share. If they're lost, each chat pays one full price, and nothing worse.

The discount works only on the same model, in the same account, and only for an unchanged start. Orders puts its instructions first and the new message last. With the time of day on top, nothing after it would match, and every message would pay the full price. The Reviews job does exactly that.

The cost: chats stick to one provider, so load can't be spread freely. We now choose well, and most large calls go to Alder. At 19:05 Ines's call goes there, and nothing comes back.

## Step 5: Try another model, but only before the first word {#elsewhere}

Alder took Ines's call and is silent. A healthy call would have started after {{first_token_s}}. She was promised a first word within {{first_target_s}}.

> Think first: Alder has said nothing for more than a second. What may the gateway do, and until when?

Wait {{wait_s}} for the first token of a call like hers. If nothing comes, close that call and send the same one to the next model on the list. This is **failover**: moving a call to another model when the first one fails.

{{figure: silent-alder@before}}

Birch gets the call, and its first token comes {{first_token_s}} later. Ines sees her first word at {{retry_first_s}}. Her pin moves to Birch, which has now read the chat.

It's safe, because Ines has seen nothing yet. It happens once, since there is time for one more try and not two. And the product must allow it. A call that named one model waits the whole {{first_target_s}}, then gets an error.

How long to wait depends on the prompt. A long one takes longer to read. So the wait grows with the part the model must read, from what that model usually takes.

After the first token the rule changes. Another model would write a different answer, and Ines would read half of each. So if five seconds pass with no token, the gateway ends the answer with "cut", and says how many tokens went out. The product then offers her "try again".

{{figure: silent-alder}}

| Option | Verdict |
|---|---|
| Ask the same model again | Works at a cost: it helps after one lost connection. When Alder is really down it adds load there, and Ines waits twice |
| Send it to both after a moment, and keep the first to start | Works at a cost: the quickest first word, but when Alder is slow every call is paid for twice |
| Switch at any moment, even half way | Works at a cost: Tuesday may turn into Thursday in the middle. Only for a product that asks for it |
| Once, before the first token, if the product allows it | Our pick |

Each try has its own number, so a late token from Alder is dropped.

The cost: Alder may charge for the prompt it read. The gateway pays that from a budget of its own, not from Orders'. And {{slow_share}} of healthy calls are slower than our wait, so they are paid for twice too, up to {{double_pay_day}} a day.

Ines is fine. But the next call goes to Alder as well, and waits just as long for nothing.

## Step 6: Stop calling a model that keeps failing {#health}

In the busiest hour {{large_rps}} go to Alder. While it's down, every one of them waits {{wait_s}} for nothing and uses up its only second try. One hiccup at Birch is then an error on somebody's screen. And if Alder charges for the prompts, that is {{dead_minute}} a minute.

> Think first: Alder is down, and every call finds that out by waiting. How do we spare the next one?

Keep a **circuit breaker** for each model, a switch that stops calls to something that keeps failing. Every gateway machine reports how each call went: whether the first token came within its wait, the gaps between tokens, how it ended. A small health service adds up the last {{health_window_s}} and tells every machine once a second.

{{figure: three-switches}}

When more than one call in ten fails, five times what a healthy model shows, the switch opens. No real calls pass, and the model is crossed out, like one that can't do the job. Then one test call goes through every five seconds. When several in a row are fine, real calls return a few at a time, so our own crowd doesn't knock Alder over again.

The first failures show after {{wait_s}}. Another second of them is a tenth of the window, and the news goes out within a second more. So for about three seconds each call finds out for itself, as Ines's did. Then new calls go to Birch with no wait.

Only some errors count. Silence, a server error and crawling tokens are signs of illness. "Your prompt is too long" is the caller's mistake, and goes straight back. Each model has its own switch, since a provider often loses one model and keeps the rest.

A model with two calls a minute can't be judged on ten seconds. Its window stretches until it holds fifty calls, and test calls, again one every five seconds, help fill it. Six failures open the switch, so that takes about half a minute.

The cost: Birch must be able to take all of it. That's {{birch_need}} in its own tokens, which fits its limit, and most days we don't use it. If both large models are out, a product hears "no model can take this". If the health service stops, each machine judges by its own calls, more slowly.

Now play 19:05 again, with Alder healthy. It still refuses Ines's call, and at once: "too many tokens this minute". Alder isn't ill. Our account is full.

## Step 7: Give each team its part of the account {#ceiling}

The Reviews job has looped since 19:00. It tries to send {{job_call_share}} of the calls for a large model, which looks harmless. In tokens it is {{job_token_share}}, and alone that is more than our account may send. So Alder refuses calls from anyone, Ines's too.

{{figure: one-minute@open}}

> Think first: Alder refuses Ines because our account is full. Who filled it, and how do we stop that without wasting room?

Alder limits our account by tokens a minute, so we share it out in tokens a minute. Each team owns a **fair share** of the account, set by its budget. Room that nobody is using is lent, up to a ceiling of {{ceiling_share}} of the account for any one team. When the account is nearly full, lending stops, and teams above their own share are refused first.

{{figure: one-minute}}

Everyone else needs {{large_tokens_min}} in this hour. The job wants {{job_tokens_min}}, and the account takes {{account_quota}}. With the ceiling, the job gets {{team_ceiling}}. Ines's call goes through.

The gateway counts the prompt before it sends anything. A call over the ceiling is told "busy, try again in so many seconds", and it costs nothing. It isn't tried at Birch either, or the job would fill that account next.

At every other model, too, no team gets more than {{team_ceiling}}. House Small's own team sets its limit, well above what the small calls need.

If Alder is full anyway and Ines's team is within its share, her call moves to Birch at once. That refusal is no sign of illness, so the switch doesn't count it.

A team's calls land on every machine. So the counts sit in the shared store, beside the pins. Checking a count and adding to it is one step there. If the store stops, each machine allows its own part of every ceiling.

| Option | Verdict |
|---|---|
| First come, first served | Breaks: the fastest sender gets the room |
| So many calls a minute for each team | Breaks: one Reviews call has the prompt tokens of {{job_times}} like Ines's |
| A fixed share for each team, never lent | Works at a cost: safe, but at night a team is refused while the account sits empty |
| A share in tokens, with idle room lent up to a ceiling | Our pick |

The cost: a team that really grows can hit its ceiling with money to spare. So these refusals are shown apart, and the team can ask for more.

The job no longer hurts anyone else. But it still sends all weekend, at full price. Who pays, and how would we know?

## Step 8: Write a line before the call, and close it after {#record}

The simplest gateway notes the cost when an answer ends. A try that never answered is never noted, and the provider may still charge for its prompt. Those tries alone are up to {{double_pay_day}} a day.

> Think first: Some tries never end, and some machines die with hundreds of answers half written. How do we still know what each one cost, and whose it was?

Write a usage record for every try, in two parts. Before the call, the gateway writes a line to a log, a file that only grows and is kept on several machines. The line holds the try's id, the team, the model and our estimate. The gateway waits a few milliseconds until the log has it.

When the answer ends, a second line closes it. It holds the provider's own counts: prompt tokens, how many of them were held from before, and answer tokens.

{{figure: two-lines}}

A meter, a program that reads the log, matches the two lines by the try's id and adds up each team. This is **metering**. A line that arrives twice counts once.

When the gateway gives up on a try, as it did at Alder, it writes the closing line itself: "given up, the gateway pays". Trying twice was our choice, not Orders'.

So only a dead machine leaves lines open. Each of its {{open_each}} answers still has a team and a price. Once it can't still be running, that team pays our estimate, marked "estimated".

Ines's call went to Birch. We counted {{prompt_tokens}} of prompt, and Birch reports {{birch_prompt}} and bills those. A bill made from our own count would be {{own_short}} short. So the closing line keeps Birch's count, and the prices that held when the call began.

Orders pays for the try that answered her.

The cost: every call waits a few milliseconds for the log. If the log can't be written, the call isn't sent. So the log runs on three machines and works with two.

Each team now has a total. The provider's total isn't the same.

## Step 9: Match our lines against the provider's, every day {#invoice}

The teams' bills must add up to the invoice. Our total for Friday is close to Birch's, but not equal. Finance can't send out the bills until someone can say why.

{{figure: side-by-side@lines}}

> Think first: Our total for Friday isn't the provider's total. What do you do before the bills go out?

Once a day a job fetches each provider's usage report and compares it with our records. It goes line by line where the report gives each call's id, and otherwise by model and day. This is **reconciliation**. Each difference has a cause, and each cause has an owner.

{{figure: side-by-side}}

Ines's call is the same on both sides. For a cut answer we had only a guess, so the provider's count wins. For a silent try they charged a prompt, and our line already says that the gateway pays.

The last is a call we never saw: somebody uses an old key outside the gateway. Its team pays, and we turn the key off.

What is left with no cause is shared between the teams that used that model, by what they spent, and shown as its own line. If it's more than {{gap_limit}} of the day, about {{gap_dollars}}, nothing is shared out. The day stays open until a person has looked.

| Option | Verdict |
|---|---|
| An account at every provider for each team | Works at a cost: the provider splits the bill, but hundreds of accounts can't lend each other room, and we must still count to hold a budget |
| Send out bills from our records alone | Breaks: the bills and the invoice drift apart, and nobody can say whose the difference is |
| Shared accounts, matched every day | Our pick |

The cost: somebody owns this job and its open days. And a day's bill is only final on the next one, when the report is in.

The bills add up now, and our own records are live. On Monday at 9:00 somebody at Reviews opens them. They say {{job_unseen}} since Friday, on a budget of {{team_budget}} for the whole month. The number was there all weekend.

## Step 10: Set the money aside before the call {#hold}

At its ceiling the Reviews job spends {{job_hour}} an hour, so its month's budget is gone after {{budget_hours}}. The total that shows it is read {{unseen_hours}} after the job began.

> Think first: Nobody knows what an answer will cost until it ends. How do you check a budget before it starts?

Ask about money before each call, not after. A budget store keeps one row for each team: its limit, what it has spent, and what is set aside.

Before a call, the gateway takes a **reservation**: it sets aside the most the call can cost. That is its prompt at the full price, plus the longest answer it may write.

A call must state that length, and gets {{max_answer}} if it doesn't. A silent provider may send the call elsewhere, so we price it on the dearest model still on its list. Where we only have a ratio, we count a little high.

If the money left covers it, the call goes. If not, it is refused. When the answer ends, the meter moves the real cost to "spent" and gives the rest back.

{{figure: ten-at-once@look}}

Suppose Reviews has one dollar left, and ten of its calls land on different machines in the same instant. If each one only looks, each sees a dollar and goes. Together they spend {{race_spend}}.

{{figure: ten-at-once}}

So checking and taking are one atomic write, a single step that no other call can slip into. Now each call sets {{job_hold}} aside. {{holds_fit}} go, and {{holds_refused}} are refused.

The limit holds, wherever the calls land. A ratio or an estimate can be wrong by a few cents a call, and no more.

Two small writes a call are {{budget_writes}} in the busiest hour, spread over a couple of hundred rows. One database carries that, with a copy that has each write before the call goes. A few milliseconds are small beside the time a model takes to begin.

If a machine dies, nothing is stuck. Each amount set aside carries its try's id. The meter prices the open line and gives the rest back. An amount with no line at all lapses by itself, once the call can't still be running.

The cost: near its limit, a team is refused with a little still unspent. And no call can start without this store. Go deeper says what happens when it stops.

The limit holds. But the first thing Reviews hears about it is a refusal, in the middle of the night.

## Step 11: Let the team choose what happens near the limit {#limit}

A refusal suits a job that sums up reviews. If Orders is refused, Ines and every other customer lose the assistant. One rule can't suit both.

{{figure: weekend@bill-only}}

> Think first: Reviews and Orders both come near their limits. Should the same thing happen to both?

Give each budget two marks. The hard one is the limit, and there every new call is refused. The **soft limit** comes earlier, at {{soft_mark}} of the budget, and what it does is the team's choice:

- Warn, and change nothing.
- Move calls to House Small, if they carry a second mark: "large, but small near the limit".
- Ask a named person for more. They raise the limit with one click, and the next call goes through.

A warning also goes out much sooner. It fires when the spending of the last hour, carried forward, would reach the limit within a day.

{{figure: weekend}}

Reviews chose the second rule, and put that mark on its calls. The job starts on Friday the first at 19:00, with the budget untouched. Within the hour Reviews gets a warning, and nobody reads it. After {{soft_hours}} it reaches the soft mark.

Until then its calls asked for a large model. Now they move to House Small, which can read prompts that long. The ceiling is the same, and each call costs a tenth, so the last fifth of the money lasts longer.

The limit stops the job after {{rule_hours}}, about one o'clock on Saturday. On Monday Reviews finds {{team_budget}} spent, not {{job_unseen}}.

Orders chose the third rule. At its soft mark a named person is asked. If they answer in time, its customers notice nothing.

| Option | Verdict |
|---|---|
| Warn the team, and refuse nobody | Breaks: nobody at Reviews reads the warning until Monday |
| Refuse at the limit, with no word before | Works at a cost: the limit holds, but Orders' customers find out before Orders does |
| Cut the answers that are running | Works at a cost: it saves the end of a few answers, and leaves people with half of one |
| The team's own rule at a soft mark, a refusal at the limit | Our pick |

An answer that is already streaming always finishes, since its money was set aside. A refusal says "budget spent", so the product can show its own message. If nobody had answered for Orders, its assistant would hand Ines to a person.

The cost: Reviews has no model for the rest of the month, unless someone raises its limit. And calls that move to House Small get weaker answers, which is why the product has to allow it first.

Spending and failures are under control. But every team's words now pass through one place, and through the same accounts.

## Step 12: Keep each team's words where they may be {#apart}

The People team sends staff letters, which may not leave the company. House Small fails while one is being read. Alder can do the call too, so failover sends it there.

{{figure: staff-letter@leaks}}

> Think first: House Small fails while it reads a staff letter. Where may the gateway send it, and how would you show that it never goes anywhere else?

The team's name travels with the call, and every shared place checks it. This is **tenant isolation**: keeping each team's data from everyone who may not see it.

{{figure: staff-letter}}

Each team has rules that say which models may see its text. The list for a call is made once, from what it needs and from those rules. Failover picks only from that list. So a letter gets an error, and never goes to Alder.

What a provider still holds needs the same care. One team's prompt must not help another team, or a quick first token would tell them that someone sent the same text. So each call asks the provider to keep that copy for its team only. Where a provider can't, a team with secrets gets an account of its own.

Our own records hold counts and never words. On a machine with hundreds of open answers, each token carries the id of its try. It goes out only on the connection that try belongs to.

| Option | Verdict |
|---|---|
| Trust each part to do it right | Breaks: failover was written to keep answers coming, and it would send the letter to Alder |
| A gateway and accounts of its own for each team | Works at a cost: nothing is shared, and no room or discount is either. Right for a team that the law asks it of |
| The team's name on every call, checked at every shared place | Our pick |

How do we show it? In the records, People must have no line at Alder or Birch, ever, and an alarm watches for one.

Two test teams also send calls through every machine all day, each with a secret word of its own. A watcher looks for either word in the wrong answer. One of them also breaks its own calls to House Small on purpose, to see that nothing goes out.

The cost: when House Small is down, People waits. And the test calls may miss a rare mistake, so the checks are what prevent it. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Ines's call on a good evening, from her chat to a closed line. It's really two calls of this shape: the model asks for the change, Orders' program makes it, and a second call writes the reply.

{{figure: flow-ines}}

And the Reviews job, which nobody else notices.

{{figure: flow-reviews}}

## In the interview {#interview}

Draw the happy path first, in five moves. Then break it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the models, the prices, the first word, who pays, whose text may go where |
| 11 | Steps 1 to 4: one address, what a call needs, the price of a call, chats that stay |
| 10 | Steps 5 and 6: a silent provider, one more try, a switch for each model |
| 9 | Steps 7 to 9: a share of the account, two lines a try, matching the invoice |
| 10 | Steps 10 to 12: money set aside, two marks, each team's text |

Work out one call's price on both providers early, on the board. Most later steps use it.

Expect pushes on an answer that stops half way, a model that crawls, a budget store that stops, and a small model that may not be good enough. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

1. Dozens of wirings: one address, an adapter for each provider.
2. The best model for everything: each call says what it needs.
3. Two price lists in different units: price the whole call.
4. A chat that is read again and again: send it back to the model that holds it.
5. A silent provider: one more try, before the first word only.
6. Every call finding out for itself: a switch for each model.
7. One team filling the account: shares counted in tokens, with a ceiling.
8. Tries that leave no trace: a line before the call, and one after.
9. Two totals that differ: match them daily, and name each cause.
10. A bill read too late: set the money aside first, in one step.
11. One rule for every team: a soft mark each team chooses, then the limit.
12. Words that could go astray: the team's name, checked at every shared place.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Checking that the small model is good enough {#good-enough}

A product marks its calls "small will do". To see if that is right, send one small call in a hundred to a large model as well, and compare. The user gets only the small model's answer. The gateway pays for the copies, up to {{sample_day}} a day.

A copy goes only to a model on its team's own list, and so does the grading. People's letters may not leave the company, so nobody copies them. That team checks a few answers itself.

{{figure: sampled-calls}}

If an answer has a fixed format, a program compares them. Otherwise a grading model does, and people check some of its grades. Each team gets its own score, with how sure we are. A small team may need a week of calls.

A team below its own bar is told, and marks those calls large. Another way is to let the small model try first, and go up when its answer looks weak. That costs a second wait.

### Finishing an answer that stopped half way {#half-answer}

By default a stopped answer ends with "cut". A product may ask for more: let the next model finish it. Birch gets the prompt and the words already sent, and goes on from there.

{{figure: joined-halves}}

That's fine for plain text a person reads. It's bad for a fixed format or a tool call, where one odd character breaks the rest. And the second half may contradict the first.

The team pays for both parts. So the gateway sets money aside a second time before Birch starts. If the budget can't cover it, the answer ends with "cut".

### Slow, but not down {#crawling}

Suppose Alder's tokens crawl, but never stop for five seconds. Its answers stay open many times longer. Soon they fill every place on every gateway machine, and calls for healthy models are refused too.

{{figure: full-of-one}}

So each machine has a cap on open answers for each model. Past it, new calls take their next choice. The switch from step 6 sees the crawl as well, since it counts the gaps between tokens.

When a user leaves, the gateway closes the provider's call too, since each further token costs money.

### Keeping whole answers in the gateway {#same-answer}

The gateway can keep an answer for a short time, filed under the team, the model, the settings and the whole prompt. If the very same call comes again, nobody pays. Exact repeats are rare in chats and common in jobs, so each product chooses.

Some gateways also reuse an answer for a question that looks similar. But "move it to Tuesday" and "move it to Thursday" look similar too. So keep that for fixed questions, such as opening hours. Kept answers never cross teams.

### When a price changes, and other small print {#a-price-changes}

Prices are never edited. A new price is a new row with the hour it starts, and each record names the row it used. So any bill can be worked out again. If we hear of a change late, the daily match shows a gap on one model, and that day is priced again.

A charge for keeping a prompt goes to the call that asked for it. A discount on the whole month's total is shared by what each team spent.

### A budget without asking the store on every call {#slices}

At a hundred times the calls, or with gateways in several regions, one store isn't enough. Then each machine takes a slice of a team's budget in one write, and sets money aside from that slice.

{{figure: slices-of-one}}

The store still hands out each dollar once, so the limit holds. The cost is money that sits unused in slices. Near the limit the slices shrink, until each call asks the store again. An unused slice goes back after a minute.

### When a part of the gateway itself stops {#lost-parts}

{{figure: what-stops}}

Most of these mend themselves, as the steps said. Two need a rule of their own.

The budget store's copy takes over in a few seconds. Until then, each machine may give a team far from its limit a small fixed credit, which is counted afterwards. A team near its limit hears "try again".

The log is stricter: with no line there is no call. We'd rather refuse than spend money we can't explain.

### What gives way first, and what to watch {#watch}

Our accounts give way first. So watch each one's tokens a minute against its limit, and ask for more well before the busiest hour reaches it.

Then watch, for each model, the time to the first word, second tries and open switches. For each team, watch dollars a call, and refusals at the ceiling and at the limit, shown apart.

Two quieter ones matter too. The share of prompt tokens the providers still held falls to nothing when a product changes the top of its prompt. And our estimates against the real prices show when a ratio has drifted.
