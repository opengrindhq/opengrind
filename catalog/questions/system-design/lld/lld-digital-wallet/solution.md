## The question {#question}

Design a wallet app. A person opens a wallet, links a card, and adds money from it. Then they send money to other people's wallets. Every amount is exact to the paisa, a hundredth of a rupee.

{{figure: route}}

We'll follow one flat's money. Leena and Omar share a flat and one wallet, which both have on their phones. Leena adds 70,000 paisa from her card, which is 700 rupees. Every amount from here on is in paisa. They buy vegetables from Ravi, and Zoya the plumber fixes their sink.

Here's one problem to keep in mind. The flat's wallet holds 50,000. Leena sends Ravi 30,000, and in the same second Omar sends Zoya 30,000. Both phones say it worked, and Ravi and Zoya have their money.

{{figure: puzzle}}

The books are the app's written record of every payment. They balance: every paisa that left one place arrived in another. Yet the wallet holds -10,000.

No money was lost and none was made up. So what went wrong, and what should have noticed? Step 10 shows how it happens, and step 11 stops it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What unit is money in, and what about a request that can't be carried out? | Whole paisa, above 0. A refused request moves no money, and says why or says false. Nothing throws. |
| How are wallets named? | W-1, W-2 and so on, in the order they're opened. One person may have several. Wallets are never removed. |
| What is a card? | Only a name. Money comes only from a card linked to that wallet. One card may be linked to several wallets. |
| When can a transfer fail? | No ref, a ref already used, a missing wallet, the same wallet twice, a bad amount, or too little money. The first that applies, in that order, is the answer. The last four leave a line in a list of failures. |
| What is a ref? | A name the caller gives each payment. Once it has moved money, the same ref never moves money again. One that was refused may be used again. |
| When do the books balance? | When all the money taken out equals all the money put in, and each wallet's balance agrees with what the books say went in and out of it. |
| Can two payments leave one wallet at once? | Yes, and they must not both spend the same money. Our tests make one call at a time, so a test must be able to show it. |
| What if the wallet changed between a payment's check and the payment itself? | Conflict, and nothing moves. That holds whenever the wallet changed at all, even if it still holds enough. The caller begins again. |

So we build five things.

- Open wallets, link cards, and add money from a linked card.
- Send money to another wallet, all of it or none.
- Record where every paisa came from and where it went.
- Keep a line for each transfer that failed, and why.
- Stop two payments from spending the same money.

A wallet never goes below 0, though it can be emptied to exactly 0. The same payment sent twice moves money once.

We leave out real card networks, fees, logins and taking money out to a bank. Everything stays in memory. A person is only the owner's name on a wallet.

## Step 1: Start with one wallet {#one-wallet}

Leena opens a wallet for the flat, and nothing in our code remembers it. Nobody could say whose it is, or how much it holds.

> Think first: A flat opens one shared wallet. What is the least our code must remember about it, and in what type is the money?

Begin with the one thing the money will sit in. A Wallet remembers three facts: its id, its owner's name, and its balance.

{{figure: map@one-wallet}}

The balance is a whole number of paisa, never a decimal number of rupees. A double, the usual decimal type, can't hold most fractions exactly: in one, 0.1 and 0.2 don't add to exactly 0.3. We promised every paisa. In Java the type is `long`, because an `int` stops at about two billion. Even a `long` wraps round to a negative number past about 9.2 quintillion, so all the wallets together may hold at most 9 quadrillion paisa.

What about a User class for Leena and Omar? It would hold one name and do nothing. Add it on the day a person has something to do, such as logging in. Until then a person is the name on a wallet, and two wallets may carry the same name.

That costs one small object for each wallet. It also means we can't list one person's wallets, except by comparing names.

One wallet works while we hold it in our hands. But Leena's phone only sends text: "W-1" and "c1".

## Step 2: Find the wallet, and check the card {#linked-card}

A request arrives: add 70,000 to W-2 from card c1. But c1 is Leena's card, and W-2 is Ravi's wallet. One wallet object can't find another, so nobody is there to say no.

> Think first: Add 70,000 to W-2 from card c1. Which class finds out whether that's allowed, and what must it have kept?

So add a class that knows every wallet, called Wallets. It holds a map, which finds a value by its key. Here the key is the id, and the value is the wallet.

{{code: Wallets.create}}

Wallets also gives out the ids: the number of wallets so far, plus one. An open with no owner is refused before it reaches the map, so it uses no id.

Where do the cards go? One set of all the linked cards won't do: c1 would be in it, and Leena's card could fill Ravi's wallet. The link is between one card and one wallet. So each wallet keeps its own set.

{{figure: card-sets}}

A set holds each name once, so linking a card twice is refused without a search.

{{code: Wallets.linkCard}}

Callers talk to one class in front, DigitalWallet. For now it does the top-up itself, in three moves:

1. Find the wallet.
2. See that the card is in that wallet's set, and that the amount is above 0.
3. Add to the balance.

That's two more classes. The rule for the next id also leans on a promise: wallets are never removed. If one were, the count would fall, and an id could be given out twice.

Now W-1 has gone from 0 to 70,000. Nothing we kept says where that money came from.

## Step 3: Write down both ends of every move {#two-sides}

Omar opens the wallet, sees 70,000 and asks: "Did you put that in, or is it a mistake?" The code can't tell him. A bug that added 70,000 by accident would look exactly the same.

> Think first: The wallet went from 0 to 70,000. What would you write down, so that anyone can see where the money came from?

Money doesn't appear. It moves out of one place and into another. So write down both ends.

The other end is Leena's card. It isn't a wallet, and we don't know its real balance. It can still be a named place in our records: `card:c1`. A named place like this is called an account.

{{figure: two-ends}}

Each end is one Entry: an account, an amount, and a line of text people can read. The amount is below 0 for money out and above 0 for money in. An entry never changes once it's made.

{{code: Entry}}

The two amounts cancel, so each move adds up to zero. Then all the moves together add up to zero too. This is **double-entry bookkeeping**: writing every move twice, once where it left and once where it arrived. People also call the two ends a debit and a credit.

A single line on the wallet, "topup 70000", would explain the balance to a person. But there'd be nothing to check it against.

The card's account now stands at -70,000, which looks wrong at first. It doesn't mean the card is in debt. It means 70,000 has come in through that card so far.

The cost is two entries for each move, kept for ever. And both get written only because our code remembers to write both. One day it will write one.

## Step 4: Refuse a move that doesn't add to zero {#whole-batch}

Someone adds a new kind of top-up, and types 7,000 for one end instead of 70,000. Both entries go into our list. The card is down 70,000, the wallet is up 7,000, and nobody notices until the sums at the end of the month don't agree.

> Think first: One day someone writes only one end of a move, or types one amount wrong. How can the code itself refuse it?

Don't let callers add entries one by one. Give the list to a class of its own, the **ledger**: the list of every entry ever made, only ever added to. From now on, "the books" means the entries in it. It has one way in, `post`, which takes the whole move at once, as a batch.

{{figure: batches}}

`post` adds up the batch first. If the sum isn't zero, or the batch is empty, it says false and keeps none of it. Otherwise it keeps all of it. So half a move can't get in through the door.

{{code: Ledger.post}}

You could check the total every night instead. That finds a mistake hours later, and not which move it was.

The ledger doesn't know what a wallet is. It knows names and amounts, which is why a card fits in it as easily as a wallet.

That's also its limit. It checks one thing, that the sum is zero. A pair with the wrong wallet in it adds to zero too, and so does a pair with the same wrong amount at both ends.

So the ledger can refuse a bad batch. It can't notice a balance that changed with no batch at all.

## Step 5: Let one class move the money {#one-mover}

A colleague adds a welcome gift of 500, as a new method in DigitalWallet. It raises the balance and posts nothing. Now W-1 says 70,500, and the books say 70,000.

> Think first: A balance and the entries must always agree. How do you stop the next method someone writes from changing only one?

Money is now in two records: the number on the wallet, and the entries. They agree only if both change together, every time. So let one class do it, and call it Payments.

{{figure: gift}}

Every kind of move is a method of Payments, with the same shape: check the request, post the batch, change the balance. Here's the top-up.

{{code: Payments.topUp}}

{{figure: top-up}}

`change` is the wallet's one method. It adds to the balance, and does one thing more that waits for step 11. A wallet changes when told, and never decides whether it should. `held` is all the money in the wallets. Only a top-up adds to it, so refusing a top-up that would pass the most we allow keeps every balance safe, and a transfer needs no such check. `topUp` doesn't read the answer from `post`, because it has just built a pair that must add to zero.

DigitalWallet goes back to being a front. It makes the wallets, the ledger and Payments, and passes each call along. If there's no such wallet, it gives a plain answer, such as a balance of 0.

Two other answers are fair, at a cost.

- The ledger changes the balance when it posts. The two stay together, but the ledger must then know wallets from cards.
- Keep no balance, and add up the entries each time. One record can't disagree with itself. But every payment would read all the entries first, to learn if there's enough.

One warning about our way: it's a rule we keep, and the language doesn't force it. Other code can still reach a wallet's number.

The flat's money is in. Now Leena wants to pay for the vegetables.

## Step 6: Check the request, then move the money {#send-money}

Leena types W-9 for W-2. A transfer looks like the same pair with two other names, so we post it: -20,000 and +20,000. It adds to zero, and the ledger keeps it. Then the code looks for W-9, and there's no such wallet.

> Think first: Leena sends 20,000 to W-9, and there is no W-9. The pair adds to zero. Who should stop it, and when?

The first half of that was right. Sending money is a pair, like the top-up, with a wallet at each end. It needs no new class. But the ledger can't know that W-9 isn't a wallet, so Payments must ask before it posts.

{{figure: wrong-name}}

So run every check while nothing has changed yet. The first "no" ends it, and its reason is the answer. Say W-1 holds 50,000, and take five requests:

{{figure: check-order}}

The first two requests have two faults each, since both ask for more than W-1 holds. Each hears only the reason that comes first, `no-wallet` or `same-wallet`. The last one asks for exactly the whole balance, which is fine: the wallet is left with 0.

Only when every check passes does the money move. Each request also carries a `ref`, the caller's own name for the payment.

{{code: Payments.transfer}}

{{code: Payments.apply}}

Nothing inside `apply` can be refused, so a transfer happens whole or not at all. The word for that is **atomic**. Taking the money first and putting it back if W-9 isn't found would be a second move, which must also work.

The ref goes in both lines, and the last line of `apply` remembers it. Step 9 says why, and shows `check`, which has two more checks to gain.

Leena's payment, with the right wallet this time and the ref veg-1, says `ok`. W-1 goes from 70,000 to 50,000, and W-2 holds 20,000.

"Whole or not at all" holds in memory, one call at a time. *A machine that stops halfway*, in Go deeper, takes the other case.

We say that the wallet's number and the books agree. So far nobody has checked.

## Step 7: Compare the balance with the books {#check-the-books}

Omar asks what happened: it was 70,000, and now it's 50,000. And we were asked whether the books balance. We hold the answer to both, with no way to ask.

> Think first: Two records of the same money: a number on each wallet, and a list of entries. Which sums would prove they agree?

Both answers are already in the ledger, so store nothing new. A wallet's history is the lines of its own entries, oldest first.

{{code: Ledger.history}}

For W-1 that gives `topup 70000 c1`, then `out 20000 W-2 veg-1`. DigitalWallet looks for the wallet first. So a wallet that doesn't exist has an empty history, and so does `card:c1`, which isn't a wallet.

To check the books, add things up two ways.

{{figure: two-sums}}

First, all the entries together must come to 0. Second, each wallet's own entries must add up to the number that wallet shows. Two small loops in the ledger do the adding: `total` for all of it, and `sumOf` for one account.

{{code: Payments.booksBalance}}

The second sum catches what the first can't. Take the welcome gift again: it wrote no entry, so the total is still 0. But W-1's entries say 500 less than W-1 does, and the answer is false.

A history reads the whole ledger. The check reads it once for the total, and once more for each wallet. For a few thousand entries that's fine. For more, keep a map from each account to its entries.

Every payment that worked can now be explained. Omar's next one won't work.

## Step 8: Keep refusals apart from the history {#refused}

Zoya has fixed the sink. Omar sends her 60,000 with the ref repair-1, but W-1 holds 50,000, so he hears `insufficient`. He calls support. They look at W-1, and find no sign that he tried.

> Think first: Omar's payment of 60,000 is refused. Support must be able to see that he tried. Where do you write it?

The history is the obvious place, and the wrong one. A history must add up to the balance, and this payment moved nothing.

{{figure: two-lists}}

You could mark the line as failed. Then every sum over a history must skip such lines, and the first one that forgets is wrong by 60,000.

So Payments keeps a second list, `failed`, with one line for each refusal: the ref and the reason. The same check that finds the reason writes the line, so a caller can't skip it. The ledger never hears of it.

The history says what happened to the money. The failures say what people asked for and didn't get.

The line has no wallet and no amount in it, because that's the format we were given. Support finds it by the ref. If they need more, make each line a small object.

Zoya agrees to take 30,000 for now.

A payment that fails is safe: nothing moved, and support can find it. What about one that worked, when the phone doesn't know it?

## Step 9: Let a ref move money only once {#used-ref}

Go back to the vegetables. Leena pressed Send, the screen froze, and she pressed again. Two good requests arrive, each for 20,000 from W-1 to W-2. Our code pays Ravi twice.

> Think first: Two requests arrive, both 20,000 from W-1 to W-2. Is it one payment sent twice, or two payments? How can the code know?

Only the caller knows, so the caller must say. That's what the ref is for. The phone makes a new one for each payment, and sends the same one again when it retries.

{{figure: pressed-twice}}

What should we remember, so that the second one is caught?

| Option | Verdict |
|---|---|
| Refuse a transfer that looks like the last one | Breaks: a second bag of vegetables at the same price is a real payment |
| Remember every ref that arrives, refused or not | Breaks: we were told a failed ref may be used again. Omar would add money, try again and hear `duplicate`, though Zoya was never paid |
| Remember a ref when it moves money | Our pick |

Payments keeps the used refs in a set, `done`. `apply` adds to it, and `check` looks in it. Here is `check`, finished:

{{code: Payments.check}}

The two ref checks come first. An empty ref hears `bad-ref`, and a used one hears `duplicate`. They leave no line in the failures, as we were told. The other four set a reason, and the end of the method writes it down.

A name used this way is an **idempotency key**: the caller's name for a request, so that sending it again changes nothing more. Our answer is `duplicate` even if the second request names another wallet or another amount.

{{figure: ref-life}}

The set grows by one ref for each payment. And it's only as good as the caller: a phone that makes a new ref for a retry still pays twice.

Everything so far has happened one call at a time. Leena and Omar have two phones.

## Step 10: Put two payments side by side {#two-halves}

Here's the puzzle from the start. W-1 holds 50,000. Leena and Omar each send 30,000 at the same moment, and it ends at -10,000. Yet `transfer` checks the balance first.

> Think first: Our transfer checks the balance before it pays. How can two payments of 30,000 still both leave a wallet that holds 50,000?

A server runs requests on threads: workers inside one program that run at the same time. One thread can stop between its check and its change, while another runs. Our tests make one call after another, so they'd never show it.

To see it in a test, cut `transfer` in two at exactly that point.

- `beginTransfer` runs all the checks and remembers the request. It moves nothing, and says `started`.
- `commitTransfer` moves the money.

Each call says which thread makes it, so a test can write down any order it likes. A small class, Pending, holds what a thread has checked and not yet done. A thread has at most one, and a second begin is told `busy`.

Now cut our transfer in two with nothing added, and the bug happens every time.

{{figure: both-begin}}

Both checks read 50,000, and both were right when they were made. By the time Omar's thread acts, his is out of date. This is a **race condition**: a result that depends on which of two callers gets there first.

The ledger can't refuse the second one. -30,000 and +30,000 add to zero, so it's a good batch. Look at where the money is. Ravi already had 20,000 from the vegetables, so W-2 now holds 50,000.

{{figure: still-zero}}

The total is 0. W-1's history adds up to -10,000, just as the wallet says. So `booksBalance` says true.

It isn't wrong. The books record what happened. They can't say that it should never have been allowed.

We pay with one more class, and two calls where there was one. Nothing is set aside at the start, so `started` is no promise. And if a commit never comes, that thread stays `busy`, though no money is stuck. Its ref isn't used up either, so a plain transfer may still use it.

Omar's check went out of date, and nothing told him.

## Step 11: Commit only if the wallet hasn't changed {#what-it-saw}

Omar's second half acts on something he saw a moment ago, 50,000, that isn't true any more. Nothing in W-1 says that Leena's payment came in between.

> Think first: Omar checked the wallet, and Leena paid before he finished. What could the wallet itself carry, so that his second half notices?

There's more than one way to notice. Remember the rule we were given: any change at all is a conflict.

| Option | Verdict |
|---|---|
| Check the balance again in commit | Works at a cost: it stops this bug. But it can't say the wallet changed while it still holds enough, and a rule beyond the balance would need repeating there |
| Lock the wallet from begin to commit, so that nobody else can use it | Works at a cost: if Leena's phone goes silent in between, the wallet stays shut until something gives up for her |
| Remember the balance, and compare that | Works at a cost: if 10,000 goes out and comes back, it sees no change |
| Remember a count of changes, and compare that | Our pick |

{{figure: there-and-back}}

So give each wallet a version: a number that goes up by one whenever its balance changes. The wallet does both in `change`, so one can't move without the other.

{{code: Wallet.change}}

Begin writes down the sender's version. The checks and their reasons are the same ones `transfer` uses.

{{code: Payments.beginTransfer}}

Commit looks at the version again. The same number means the sender's wallet hasn't changed, so what the check read there still holds, and the money can move. A different number means `conflict`: move nothing.

{{code: Payments.commitTransfer}}

Commit looks at the ref again too, since another payment may have used it in the meantime. And whatever the answer, the Pending is gone, so the thread is free to begin again.

Run the same four calls. W-1 has changed twice so far, so it's at version 2.

{{figure: one-wins}}

Omar begins again, and now his check reads 20,000. He hears `insufficient`, and the failures get a line for repair-2.

He adds 10,000 from the card. That brings W-1 to 30,000 and version 4. He begins and commits once more, and this time Zoya has her money. W-1 holds exactly 0.

This is **optimistic locking**: hold nothing while you wait, and check at the end whether anything changed.

Only the sender's version counts. Money arriving for Zoya can't make Omar's check wrong. And the version guards only what's in the wallet: a rule kept somewhere else, such as a daily limit, can change without moving it.

The cost is that some good payments are refused. Had 10,000 arrived between Omar's halves, he'd hear `conflict` too. On a wallet that many people pay from at once, callers would keep beginning again.

That's everything we were asked for. One thing to add on a real server: the look and the change inside commit must themselves be one step. *The same two payments on real threads*, in Go deeper, does that.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the left. Callers talk to DigitalWallet. Payments checks every request and moves all the money. Wallets finds a wallet, the Ledger takes only moves that add to zero, and a Pending waits between the two halves.

Here's the payment for the vegetables, through all of it. W-1 holds 70,000, and Leena sends 20,000.

{{figure: pay-ravi}}

And here's Omar's last try, in two halves. W-1 holds 30,000 at version 4, and he sends it all.

{{figure: omar-pays}}

Two guards do two jobs. The ledger makes sure that no money appears or vanishes. The version makes sure that nobody spends on an old look at the wallet. Neither can do the other's work.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the unit, the refusals, the ref, two payments at once |
| 7 | Steps 1 and 2: the wallet, the one that finds it, the cards |
| 10 | Steps 3 to 5: two entries, the ledger, one class that moves money |
| 8 | Steps 6 and 7: the checks, the transfer, the sums |
| 5 | Steps 8 and 9: refusals, and a request sent twice |
| 10 | Steps 10 and 11: two payments at once, and a change or two |

Say early that a card is an account too. Then a top-up and a transfer are the same thing. So are a refund and a cashback, which are in Go deeper.

Write `post`, `apply` and the commit in full. The rest can be a name and a line of talk. If time runs short, speak the history and the failures, and keep the last ten minutes for the race. It's what the prompt asks about when it mentions two transfers at once.

Have the case ready with its numbers: 50,000, two payments of 30,000, and what each call reads. Then expect to be asked for a refund, a cashback, a daily limit or a second currency. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed 70,000 paisa, and asked at each hop where it came from and where it went.

1. Nobody remembered the wallet: an id, an owner, a balance in whole paisa.
2. A card that wasn't linked there: a map of wallets, and a set of cards in each.
3. A balance nobody could explain: two entries for every move.
4. A mistyped amount: a ledger that refuses a batch that doesn't add to zero.
5. A gift that changed one record: one class that moves money.
6. A wallet that isn't there: check everything, then move.
7. A balance nobody had checked: two sums.
8. A refusal nobody could see: a list of its own.
9. A button pressed twice: a set of used refs.
10. Two payments at once: a transfer cut in two, so that a test shows it.
11. An old look at the wallet: a version, compared at the end.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A payment that is given back {#refund}

"A transfer can be refunded later. How is that added?"

{{figure: twist-refund}}

A refund is one more pair, the other way round. The old entries stay, since the first payment did happen.

Payments needs to know what the ref paid for. So its set of refs becomes a map, from the ref to a small record, Transfer: both wallets, the amount, and whether it was given back. Refunding veg-1 takes 20,000 from W-2, returns it to W-1, and marks the record. A second refund finds the mark and is refused.

Ravi may have spent the money by then. No wallet goes below 0, so the refund is refused, and someone must decide who waits.

Both versions go up, as with any move. So a payment Ravi has begun and not committed gets a conflict.

### Two percent back from the company {#cashback}

"The company pays 2 percent cashback into a wallet after some transfers. Where does that go?"

{{figure: twist-cashback}}

The money has to come from somewhere, so the company gets an account, `company`, as the card did. Cashback is one more pair: -400 there and +400 for W-1, on Leena's 20,000. We pay the sender. Ask, because "a wallet" could mean either.

A small rule, Cashback, takes a transfer and returns an amount. Whole paisa need a stated rounding, so round down. If it returns 0, nothing is posted.

`apply` makes one call more, so both ways of paying get it. Payments posts the pair and raises the wallet. Posting alone isn't enough: W-1 would still say 50,000 while its entries said 50,400, and the books wouldn't balance.

The checks don't change. The sender's version goes up once more, because its balance changed again.

### A daily limit on what a wallet sends {#spending-limit}

"Each wallet gets a daily spending limit. What changes?"

{{figure: twist-limit}}

A new class, Limits, keeps each wallet's cap and what it has sent each day. `check` asks one more question, with a reason of its own. `apply` adds to the day's sum.

The day comes in as an argument on `transfer` and `beginTransfer`, so a test can say which day it is. Pending keeps it for the commit.

Do two payments at once get past the cap? Say W-1 holds plenty, its cap is 60,000, and 20,000 has gone today. Leena and Omar each begin 30,000, and each fits.

Leena commits, and Omar hears `conflict`, since her payment moved the version. He begins again, and is over the limit.

But lowering a cap changes no balance, so it doesn't move the version. A payment already begun goes through under the old cap. Accept that and say so, or ask Limits again in commit.

### Rupees and dirhams {#currencies}

"Wallets can hold rupees or dirhams, and a transfer between them converts. What changes?"

{{figure: twist-currencies}}

This one reaches furthest. A dirham is the money of the United Arab Emirates, and a fils is a hundredth of one. Minus 20,000 paisa and plus 869 fils don't add to zero, and adding them means nothing. So each entry carries its currency, and a batch must add to zero in each currency by itself.

That takes four entries, through the company's account. W-1 pays 20,000 paisa to the company. Then the company pays 869 fils to W-2.

Rates is a new class with a rate and a rounding. Here a fils costs 23 paisa, rounded down. The 13 paisa left over stay with the company, where the entries show them.

Payments posts the four, and the ledger adds up by currency. If the rate can move between the two halves, Pending keeps the one that was promised.

### The same two payments on real threads {#real-threads}

Step 11 stops Omar when Leena's commit comes first. On real threads, the two commits can overlap. Both read version 2, both find it unchanged, and both pay.

{{figure: two-commits}}

Comparing and changing must be one step. A lock does that: only one thread can hold it, and the others wait. One lock in DigitalWallet covers everything, since every call comes through there.

```java
private final Object lock = new Object();

public String commitTransfer(String thread) {
    synchronized (lock) {
        return payments.commitTransfer(thread);
    }
}
```

```python
def __init__(self):
    # ...the three parts, as before
    self.lock = threading.Lock()

def commit_transfer(self, thread):
    with self.lock:
        return self.payments.commit_transfer(thread)
```

Every public method takes it the same way, those that only read too, or they could see a payment half made. Nobody holds it between begin and commit. That gap is what the version guards.

The reference code after this story has no lock. Our tests make one call at a time, so it doesn't need one.

One lock means that one payment runs at a time, in the whole app. A lock for each wallet lets more run, but a payment then needs two.

{{figure: two-locks}}

If Leena pays Ravi while Ravi pays her, each can hold one lock and wait for ever for the other. That's a **deadlock**. So always take them in the same order, such as by id. The ledger, the set of refs and the lists are shared by every wallet, so they'd each need a guard of their own.

### A machine that stops halfway {#saved}

Everything we built is in memory, so a restart loses all of it. A real wallet saves to a database, and a machine can stop between two saves.

{{figure: crash}}

A transaction is a group of changes that a database keeps whole or not at all. Put the ref, both balances and both entries in one. Here's Leena's commit, with the version first and then the ref, as in step 11:

```sql
BEGIN;
UPDATE wallets SET balance = balance - 30000, version = version + 1
  WHERE id = 'W-1' AND version = 2;
INSERT INTO used_refs (ref) VALUES ('veg-2');
UPDATE wallets SET balance = balance + 30000, version = version + 1
  WHERE id = 'W-2';
INSERT INTO entries (account, paisa, line) VALUES
  ('W-1', -30000, 'out 30000 W-2 veg-2'),
  ('W-2', 30000, 'in 30000 W-1 veg-2');
COMMIT;
```

After the first update, the code asks how many rows it changed. None means that the version moved, so the answer is `conflict`. The table `used_refs` allows each ref once, so a used one fails at the insert: that's `duplicate`. Either way, the whole transaction is undone.

The list of failures is saved by itself, since there's no move to undo with it.

A Pending can be lost in the restart. Nobody was paid, so the caller begins again. If the machine stopped just after the commit, the phone heard nothing and begins again with the same ref. It hears `duplicate`, and knows that the payment went through.

### In a machine coding round {#coding-round}

Here the code has to run. Make one file for each job, named after the job, since the reviewer opens the file tree first.

- The front: `solution.py`, or `DigitalWallet.java`.
- The wallets and their cards: `wallets.py`, or `Wallets.java` and `Wallet.java`.
- The entries and the sums: `ledger.py`, or `Ledger.java` and `Entry.java`.
- The checks and the moves: `payments.py`, or `Payments.java` and `Pending.java`.

{{timeplan}}

Write the ledger in the first part, because a top-up already needs it. The two halves come last, and they should reuse `check` and `apply` as they are.

Write a small demo that runs the flat's story: the top-up, the vegetables, the refused 60,000, and the two payments at once. At the end, print three histories, the failures and whether the books balance.

Then expect these.

- "Where does a refund go?" One more method in Payments, as step 5 set it up.
- "Why is there no User class?" It would hold a name, as step 1 says.
- "Why no class for each kind of move?" They'd differ only in which two accounts they name. Show step 3.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last. The code in the steps is the finished version, so leave out what a later part adds.

**Wallets and cards** is steps 1 to 5. Each call is a look in a map and a set. These tests catch people:

- a top-up from a card that's linked to another wallet
- an open with no owner, which must not use up an id

**Transfers and the ledger** is steps 6 to 9. A transfer is a few lookups, while a history and the check of the books read the whole ledger. These tests catch people:

- exactly the whole balance, and one paisa more
- one request with two faults
- a ref that failed, used again, and a used ref with another amount

**Two transfers at once** is steps 10 and 11. Both halves cost the same as a transfer. These tests catch people:

- `busy`, which comes before any other check
- money arriving between the halves, which is a conflict though there's enough
- a thread that begins again after its conflict
