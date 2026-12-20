## The question {#question}

Design a blackjack table. A dealer and a few players play rounds. Each round the players bet, everyone gets two cards, and the players act in turn. Then the dealer draws by a fixed rule, and each hand is paid by comparing it with the dealer's.

A hand's total is the sum of its cards. J, Q and K count 10, and an ace counts 11 or 1. Over 21 is bust. An ace and a card worth 10 as the first two cards is a blackjack.

We'll follow one evening at one table. It has two seats, each with 100 chips. Ada sits in seat 0 and Ben in seat 1. The caller loads the shoe, the box the cards are dealt from, with sixteen cards in a fixed order.

{{figure: evening}}

{{fig:evening}} shows the table before the first deal. In the first round, Ada stands on 10 and 9, and Ben's A and 5 take a 7 and an 8 to make 21. The dealer shows a 6, turns up a 10 and draws a 3. Ada ties and Ben wins.

Four more rounds follow: a blackjack and a bust, Ada's double, her split, and new house rules.

Here's one problem to keep in mind. In the fourth round Ada splits a pair of 8s into two hands, 8 10 and 8 2. Ben's 10 9 waits after them.

{{figure: two-hands}}

Ada stands on her 18, the first hand in {{fig:two-hands}}. Whose turn is it, and what does turn say? Step 10 answers it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| Do suits matter, and where do the cards come from? | No: a card is its rank, A, 2 to 10, J, Q or K. The caller loads a list, dealt in order. After the last card it starts again from the first, and it keeps its place between rounds. |
| How are seats numbered, and what do chips count? | From 0, one to five seats, each with the same chips to start. A bet leaves the chips at once. A seat that doesn't exist has -1 chips. |
| What bets are allowed, and when can a round start? | One bet per seat, between rounds, from 1 up to the seat's chips. A round needs a bet and a loaded shoe. |
| Who acts when, and what do players see? | Seats in order, one hand at a time, until they stand or reach 21 or more. A blackjack at the deal is done at once. The dealer shows one card until the players are done. |
| How does the dealer play? | A dealer's blackjack ends the round at the deal. Otherwise the dealer draws below 17 and stands on any 17. It draws nothing if every hand is bust or a blackjack. |
| How is each hand paid? | Bust loses. A blackjack wins its bet and half again, rounded down. Against a dealer's blackjack it's a push, a tie that gives the bet back. Otherwise beating the dealer, or a bust dealer, wins as much as the bet, and a tie pushes. |
| What will change, and can two calls come at once? | More player choices, and house rules that change between rounds. Design for one call at a time, but say what breaks with two. |

So we build a table that takes bets, deals from a loaded shoe, lets seats act in turn, lets the dealer draw by a rule and pays every hand once. Player choices and house rules come later, without rewriting the round.

Two promises sit above the rest. A refused call returns false, -1, the empty string or an empty list. It never throws, and changes nothing. And nothing is random: the same shoe and the same calls always give the same cards and results.

We leave out suits, shuffling, player names, a screen and a main program: the tests call one class. Many tables and two calls at once are out too; Go deeper says what changes for each.

## Step 1: Let a hand count itself {#hand}

Ben holds A and 5, then takes a 7. Count the ace as 11 and he has 23, bust. But he isn't: the ace can count 1, and he has 13. Nothing yet holds his cards, let alone counts them.

> Think first: Ben holds A, 5 and 7. What is his total, and how does the hand work it out?

Of the prompt's nouns in {{fig:nouns}}, start with the one every rule asks about, the hand.

{{figure: nouns}}

A card is only its rank, a word such as A, 7 or K. A Card class with a suit would carry a suit nobody reads. A Hand keeps its cards in the order dealt, and add puts one more on the end. It works out its total each time it's asked, and never stores it.

Counting every ace as 11 makes Ben's A 5 7 a bust 23. A running total that counts an ace as 11 and takes 10 off once if it goes over breaks too. On A 5 A 9 it runs 11, 16, then 17 after the cut, then 26, bust. Counted from the cards, it's 16.

{{figure: aces}}

So count from the cards in two moves, as {{fig:aces}} does. First count every ace as 1: that's the hard total. value gives one card's worth. An ace is 1, J, Q and K are 10, and the rest are their number.

Each piece of code is shown in Java and in Python. Names are written the Java way here; Python spells them in snake_case, such as hard_total. In Python, value is a function beside the class.

{{code: Hand.hardTotal}}

Then, if the hand holds an ace and 10 more fits within 21, add 10, once. Two aces as 11 would make 22.

{{code: Hand.soft}}

{{code: Hand.total}}

A hand with an ace counted as 11 is a **soft hand**: one more card can't bust it, since the ace can still drop to 1. Ben's A 5 is a soft 16. With the 7 it's a hard 13.

busted says whether the total is over 21. blackjack says whether the hand is 21 with its first two cards; step 10 adds its last check.

{{code: Hand.busted}}

Ada's 10 9 is 19. A K is a soft 21, and a blackjack.

{{figure: map@hand}}

The cost: the total is counted again each time it's asked. A hand stops at 21, so it holds only a few cards.

A hand can count its cards. Nothing yet hands it any, in an order a test can know.

## Step 2: Deal from a shoe in a known order {#shoe}

Ben's 7 has to come from somewhere, and a test must know which card comes next. Cards shuffled at random would deal a different round on every run, and no test could say what's right.

> Think first: The first round used nine cards. Where does the card that starts the second round come from?

| Option | Verdict |
|---|---|
| Shuffle a deck at random | Breaks: the same calls deal different cards on every run, so no test has one right answer |
| Remove each card from the list as it's dealt | Works at a cost: the list empties, so starting again from the first card needs a second copy of it |
| Keep the list, and the place of the next card | Our pick |

A Shoe holds the cards in the order loaded, and one number, next, that marks where to deal from. draw returns the card there and moves on by one. After the last card the place goes back to the first, so a short list never runs dry.

Nothing is taken out, and the place isn't reset between rounds. valid checks a list before it becomes a shoe: at least one card, and every card a rank.

{{code: Shoe}}

The % in draw is the remainder after dividing by the list's length, so after the end of the list the place goes back to 0.

{{figure: shoe}}

{{fig:shoe}} follows the evening's first shoe. The first round uses its first nine cards, so the second starts at the A. The second uses the other seven, so the next draw would be the 10 at the top.

A list holding a 1 is refused, since 1 is no rank, and so is an empty list. Making a fresh shoe from the list at every round breaks: each round would start from the first card, and we were told the shoe keeps its place.

{{figure: map@shoe}}

The cost: the loaded list and one number. A short list deals the same cards again, which a real shoe never would.

The shoe can deal, and a hand can count. Nobody holds the shoe yet, or the chips the players bet.

## Step 3: Keep what lasts on a table {#table}

Ada bets 10 of her 100 chips, then tries to bet 5 more. Ben bets 500, more than he has. Nothing holds a seat's chips, so nothing can refuse either.

> Think first: Ada has bet 10 of her 100 chips. What do her chips say now, and who refuses her second bet?

Add the class that lasts from one round to the next: Table. It keeps each seat's chips and bet, in lists by seat number. It also keeps the last shoe it was given: loadShoe makes a Shoe only from a list that passes valid.

A bet is checked first. The seat exists, it hasn't bet yet, and the amount is from 1 up to its chips. The first check is seatOk's: a seat runs from 0 to one less than the seat count.

Then the chips leave the seat at once, and the bet waits in the table's list until the deal. So chips never count a bet in play. Table.bet is shown in step 4, where its last check arrives.

{{figure: bets}}

{{fig:bets}} follows each bet. Ada bets 10, and her chips say 90. Her second bet, of 5, is false. So are Ben's 500, his 0 and a bet for seat 2, which doesn't exist, while his 20 leaves him 80.

Asked for seat 5's chips, the table answers -1.

{{code: Table.seatChips}}

A Player class with a name and chips works at a cost: a player here is a seat with chips, which the lists already hold. Taking the chips only at the payout breaks: we were told a bet leaves the chips at once.

The tests are written against a class named Blackjack, so it must exist as well. We'll call it the front: the class the tests call. It passes each call to the table and holds no rule of its own.

{{code: Blackjack.bet}}

That makes it a **facade**: one small class in front that passes calls on, so the classes behind it can change. Every later call on Blackjack passes on the same way.

{{figure: map@table}}

The cost: every call now passes through one more class. A bet waits in the table's list only until the deal.

Both bets are in. Nothing yet deals, or knows that a round has begun.

## Step 4: Make a new round at each deal {#round}

The deal gives two cards each to Ada, Ben and the dealer, and hides the dealer's second. All of that belongs to this round: the next one starts with new hands, and nothing of this one may carry over.

> Think first: Two cards each are out. Which object holds them, and what happens to them at the next deal?

| Option | Verdict |
|---|---|
| Keep the hands and the dealer's cards on the table, and clear them at each deal | Works at a cost: each new field must be cleared by hand, and one that isn't leaks into the next round |
| A new round object at each deal | Our pick |

So deal makes a new Round from the bets, in seat order, and the shoe. The bet moves from the table's list to its hand. A Hand now also knows its seat and its bet, and the table's list is cleared for the next round. The dealer gets a Hand too, with seat -1 and a bet of 0.

The round deals in two passes. Each gives one card to each hand in seat order, then one to the dealer. Round.deal is shown in step 6, where its last lines arrive.

{{figure: deal}}

{{fig:deal}} numbers the six cards of the first deal. Two cards to Ada, then two to Ben, would break: Ben's A would go to Ada. Showing both of the dealer's cards breaks too: one stays hidden until the players are done.

deal needs a bet placed and a shoe loaded. The table keeps the round until the next deal, so hand and dealer still show the last one. hand gives a seat's hands as text, such as 10 9.

The round will say when it is over, with a flag, over. Until then the table is playing: playing is true when it holds a round that isn't over. While it's playing, a bet, a new shoe and another deal are refused.

{{code: Table.bet}}

dealer shows the first card and a question mark while the table is playing, and every card once the round is over.

{{code: Table.dealer}}

loadShoe makes the same check first, and phase says playing or betting from it.

{{figure: phases@playing}}

{{fig:phases}} shows the phases so far: betting until deal says true, then playing. That's a **state machine**: a fixed set of states, and the only calls that move between them.

After our deal, Ada's hand shows 10 9 and the dealer 6 ?. A bet, a new shoe or another deal now returns false.

{{figure: map@round}}

The cost: a new object at every deal. The old round is kept until the next deal replaces it.

The cards are out. But nothing decides who may act, and anyone can ask for a card.

## Step 5: Let the first hand not done act {#turns}

Ada acts first, but Ben asks for a card before she has. Nothing stops him, because nothing knows whose turn it is.

> Think first: Ada has stood, and Ben's hand reaches 21. How does the round know whose turn it is after each call?

Each hand gets a flag, done. stand sets it. hit adds a card, and sets it when the total reaches 21 or more. So a bust or a 21 ends the hand without a call.

At the deal, a blackjack, 21 on the first two cards, is done at once. If the dealer has a blackjack, every hand is done, since no move can change the result.

| Option | Verdict |
|---|---|
| A seat number that moves on after each stand or bust | Works at a cost: every way a hand ends must move it, and it must skip a hand done at the deal, like Ada's blackjack in the second round |
| The first hand in the list that isn't done | Our pick |

So the hand to act is never stored. It's the first hand in the round's list that isn't done.

{{code: Round.current}}

The table finds that hand and compares its seat with the caller's. So a call out of turn is refused before the round is asked. acting gives the hand when it's this seat's turn, and nothing otherwise.

{{code: Table.acting}}

Table.hit and Table.stand ask acting first, then pass on to the round. turn says the seat of the hand to act, or -1 when nobody may act.

{{code: Table.turn}}

Passing the caller's seat into the round works at a cost: the round would deal with callers as well as hands.

{{figure: turn}}

{{fig:turn}} follows the first round. After the deal, turn is 0, and Ben's hit is false. Ada stands, and turn is 1; her second stand is false. Ben hits a 7 for 13, then an 8 for 21, done without a call, and turn is -1.

In the second round, Ada is dealt A and K, a blackjack. Her hand is done at the deal, so turn starts at 1, and her hit is refused.

{{figure: map@turns}}

The cost: the list is read from its start each time. It holds one hand a seat, five at most.

Ben's 21 is done, and no hand is left to act. The dealer still shows 6 ?, and nothing turns up the hidden card.

## Step 6: Let the dealer play by a rule it is handed {#dealer-draws}

Ben's 21 ends the last hand. The dealer's hidden card is a 10, so the dealer holds 6 and 10, 16. It must turn that card up and draw, and no code does either.

> Think first: Every hand is done. When should the dealer draw, and where does the rule for drawing live?

After every change, the round looks for a hand to act, in a method called advance. When none is left, the dealer plays and the round is over. dealer now shows every card.

The dealer draws only if some hand still needs beating, one that is neither bust nor a blackjack. Otherwise no card it takes can change a result. It draws below 17 and stops on any 17, soft or not.

| Option | Verdict |
|---|---|
| A loop that draws below 17, written in the round | Works at a cost: right today, but every change of house rule would be an edit to the round, the class every call goes through |
| A rule the table keeps and hands to each round | Our pick |

The house will change its rules between rounds, and a round is new at each deal, so the rule lives outside the round. StandSoft17 is the rule. It answers one question, hits: does this hand take another card?

{{code: StandSoft17.hits}}

HouseRules is what the house has decided. For now it holds one field, dealer, the dealer's rule. The table gains a field, rules, and keeps one HouseRules there. The Round constructor gains rules too, so every round is handed it, and only asks.

{{code: Round.advance}}

After its two passes, deal marks the blackjacks done and calls advance, so a round can end at the deal.

{{code: Round.deal}}

Round.hit draws a card, marks the hand done at 21 or more, and calls advance. Round.stand is the same without the card.

{{code: Round.hit}}

A dealer who always plays out its hand breaks: we were told it draws nothing when no hand needs beating. Drawing as soon as the deal is done breaks too: the dealer plays once the players are done.

{{figure: dealer}}

{{fig:dealer}} shows the first two rounds. In the first, 16 is below 17, so the dealer draws the 3, makes 19 and stops. dealer shows 6 10 3, and turn is -1. In the second, Ada has a blackjack and Ben busts on 10 6 9. No hand needs beating, so the dealer stays on 5 9.

{{figure: phases}}

The over flag moves the table back to betting, as {{fig:phases}} now shows.

{{figure: map@dealer-draws}}

The cost: two small classes for one rule, until the house asks for another.

The first round is over, and nobody has been paid.

## Step 7: Settle every hand once, at the end {#settle}

The first round is over. Ada's 19 ties the dealer's 19, and Ben's 21 beats it. Their chips still say 90 and 80, and nothing says who won.

> Think first: Ada stood on 19, and the round is over. Who works out what she gets back, and who changes her chips?

Two questions, two homes. The round says how each hand ended, since it holds both hands. It checks in the order {{fig:outcomes}} shows, and the first that holds decides.

{{figure: outcomes}}

1. A bust hand loses, even when the dealer is bust too.
2. A dealer's blackjack beats everything but a blackjack, which pushes.
3. A blackjack wins.
4. A higher total wins, and any total wins against a bust dealer.
5. An equal total pushes, and a lower one loses.

{{code: Round.outcome}}

The order matters. Check the dealer's bust first, and a hand bust on 26 would win against a dealer bust on 25. That happens when another hand stands, so the dealer draws.

A win gets back twice the bet, a push the bet, a loss nothing. A blackjack gets its bet plus half again, rounded down. That ratio, 3 to 2, is the house's to say, so HouseRules keeps it in a field, pays, and blackjackWin works out the extra.

{{code: HouseRules.blackjackWin}}

{{code: Round.payout}}

The table changes the chips, once, straight after the call that ended the round. It also keeps each seat's results, the words for how its hands ended. So chips have one home, the table.

{{code: Table.settleIfOver}}

Table.hit and Table.stand end by calling settleIfOver. So does deal, since a round can be over at the deal.

{{code: Table.deal}}

Paying each hand as it ends breaks: Ada's hand ended when she stood, before the dealer played. Letting the round add the chips works at a cost: chips would change in two classes.

{{figure: payout}}

{{fig:payout}} follows the first round. Ada pushes and gets 10 back, so she has 100. Ben wins and gets 40 back, so he has 120.

In the second round, Ada's blackjack on 10 wins 15, so she gets 25 back and has 115. Ben is bust, and has 100.

Had that dealer been dealt A and K, the round would be over at the deal. Ada's blackjack would push, and Ben's 16 would lose without his acting.

{{figure: map@settle}}

The cost: each outcome is worked out twice, once for the chips and once for results.

Every part of a round works on its own. Nobody has played one through.

## Step 8: Play the first round by hand {#trace}

An interviewer will ask "show me it works". Say the state after each call, aloud, before they find the mistake for you.

> Think first: Ben's second hit makes 21. What has happened by the time that call returns?

Run every call of the first round through the classes. After each, say what it returned, whose turn it is, both totals, and what the dealer shows.

{{figure: trace}}

Read {{fig:trace}} a row at a time. Slow down where code usually goes wrong.

1. Ben's hit before Ada has acted returns false and changes nothing.
2. On Ben's 7 the ace drops from 11 to 1, so he has 13 and may hit again.
3. Ben's 8 makes 21, and the hand ends without a stand.
4. That same call ends the round, plays the dealer and pays, all before it returns.

Two slips come up: the dealer turning up its card when Ada stands, though Ben is still to act, and Ben's ace still counting 11 after the 7.

Straight after Ben's last hit, turn is -1, the dealer shows 6 10 3, results say push and win, and the chips are 100 and 120.

The cost: a few minutes of the round, and it finds mistakes while they are cheap to fix.

The round is right for hit and stand. Players were promised more choices than those two.

## Step 9: Double the bet for exactly one card {#double-down}

In the third round Ada holds 6 and 5, 11, against the dealer's 9. She wants to double her bet and take exactly one more card. The table has no such call.

> Think first: Ada doubles on 11. Where do the extra 10 chips come from, and where does the doubled bet live?

Doubling down is a third action on the hand to act. The table checks the turn, that the hand has exactly two cards, and that the chips cover the bet again. Then it takes those chips.

{{code: Table.doubleDown}}

The round doubles the hand's bet, since the bet has lived on the hand since the deal. It draws one card, and marks the hand done whatever the total.

{{code: Round.doubleDown}}

Everything after is as before. A win already pays twice the hand's bet, so settling doesn't change. Blackjack.doubleDown passes the call on.

Doubling the bet in the table's list breaks: that list was cleared at the deal. Drawing the card the way a hit does, and keeping the hand open, breaks too. Ada's 10 ends it at 21 anyway, but a 2 would leave her on 13, free to hit again.

{{figure: double}}

{{fig:double}} follows Ada's double, from a new shoe. Ada and Ben bet 10 each, leaving 105 and 90. Ada gets 6 5, Ben 10 3, and the dealer 9 ?. Ben's double is false, out of turn.

Ada's is true: her chips drop to 95, and a 10 makes 6 5 10, 21. Turn is 1.

Ben hits a 5 for 18. His double is now false, on three cards, so he stands, and the dealer has 9 8, 17. Ada wins on 21: 40 back, 135. Ben gets 20 back and has 110.

{{figure: map@double-down}}

The cost: one more check, one more action and one more call.

A double changes one hand. The other new choice turns one hand into two, in the middle of the turn order.

## Step 10: Split a pair into two hands {#split}

This is the problem from the start. In the fourth round Ada holds 8 and 8 against the dealer's 10. She wants two hands, each with one 8 and its own bet of 10, both played before Ben.

> Think first: Ada has split her 8s and stood on the first hand. Whose turn is it, and what had to change for that to be right?

The table checks the turn, a pair of the same rank, a hand not itself from a split, and chips to cover the bet again. Then it takes the chips.

{{code: Table.split}}

The round makes two hands. Each has one of the cards, the same bet, and a mark, fromSplit. They take the old hand's place in the list, and each takes a second card at once, the first hand first.

{{code: Round.split}}

Python's Hand takes its first card when it's made, and Java's adds it after.

Split aces take their one card each and are done. So is any hand from a split that makes 21 with its two cards. That hand is 21, not a blackjack, which is why blackjack also asks that the hand not come from a split.

{{code: Hand.blackjack}}

Nothing about turns changes. The hand to act is still the first one not done, so Ada plays both halves before Ben. After she stands on her 18, turn still says seat 0, for her second hand.

{{figure: split}}

{{fig:split}} follows the list. Ada and Ben bet 10 each, and the deal gives Ada 8 8 and Ben 10 9. Ben's split is false, out of turn. Ada's is true: she has 115 chips and two hands, 8 10 and 8 2, and turn is 0.

She stands, and turn is still 0. She hits to 8 2 4, then 8 2 4 10, 24, bust, and turn is 1. Ben stands, and the dealer has 10 7.

Ada's 18 wins and her 24 loses, so she has 135. Ben wins and has 120.

10 and K can't be split, since they aren't the same rank, nor can a hand from a split. Split aces dealt K and 5 are both done at once, and the A K wins as a 21.

A list of hands for each seat, with an index, works at a cost: the round's list already holds Ada's hands in order. Paying the split A K as a blackjack, or letting split aces play on, breaks what we were told.

{{figure: map@split}}

The cost: a second bet, and a mark on each hand that the split and blackjack checks read. The list is now ten hands at most.

The players have all their choices. The house now wants to change two of its rules.

## Step 11: Let the house change its rules between rounds {#house-rules}

The house wants the dealer to draw on a soft 17, and a blackjack to pay 6 to 5. In the fifth round the dealer is dealt A and 6, a soft 17, and Ben a blackjack.

> Think first: The house wants the dealer to draw on a soft 17 and a blackjack to pay 6 to 5. Which classes change, and which don't?

Both rules already have a home, HouseRules, so the change goes there.

| Option | Verdict |
|---|---|
| A flag the round checks inside its dealer loop | Works at a cost: each new rule is an edit to the round, which must then know every rule |
| A payout class for 3 to 2, and another for 6 to 5 | Works at a cost: two classes that differ in two numbers |
| A new dealer's rule class, and the payout as a ratio, both in HouseRules | Our pick |

The new dealer's rule is one class, HitSoft17. It draws below 17, and also on a 17 that counts an ace as 11.

{{code: HitSoft17.hits}}

Both rules now answer one question, hits. In Java both implement an interface, DealerRule: a type that names the methods a class must have, not how they work. StandSoft17 gains only `implements DealerRule`, and HouseRules' field takes that type. In Python any object with hits will do.

A blackjack's payout is a ratio, so 6 to 5 is two numbers, not a class. setRule takes a rule's name, and HouseRules.set knows the four.

{{code: HouseRules.set}}

The table refuses a change while a round is in play, so one round is played by one set of rules. Blackjack.setRule passes the call on.

{{code: Table.setRule}}

A change during a round would break that: Ada would stand against one dealer's rule and be beaten by another. HitSoft17 as a subclass of StandSoft17, a class that extends it and takes its code, works at a cost: one rule would lean on how the other is written.

Round, Hand, Shoe and Round.payout don't change. Two classes with one method, swapped behind an interface: that's the **strategy pattern**, rules with the same method in classes of their own, so one can be swapped for another.

{{figure: soft-17}}

Between rounds, the names dealer-hits-soft-17 and blackjack-pays-6-5 return true. A name with no rule, such as dealer-hits-17, returns false. In the fifth round, Ada gets 10 9, Ben A K, and the dealer A ?. dealer-stands-soft-17 now returns false, since a round is in play.

Ada stands. The dealer's A 6 is a soft 17, so it draws the 4 and makes 21. Ada's 19 loses, and she has 125. Ben's blackjack on 10 wins 12: 22 back, 132.

{{fig:soft-17}} sets that beside the old rules, where the dealer stays on 17, Ada wins and Ben gets 25 back.

{{figure: twist-house-rules}}

{{figure: map@house-rules}}

The cost: each new rule is a new class and a new name in HouseRules.set, so that one method grows with every rule.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the top. Blackjack passes every call to Table, which keeps what lasts all evening, checks turns and chips, and pays once a round is over.

A Round, new at each deal, finds the hand to act, plays the dealer and says what each hand gets back. A Hand counts itself, and HouseRules holds what the house decided.

Here's Ben's last hit in the first round, from the front to the dealer's rule.

{{figure: last-hit}}

Each class has one reason to change: a new action opens Round and Table, and a new dealer's rule is a class and a name.

## In the interview {#interview}

Write only the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: cards, seats, bets, what's refused |
| 12 | Steps 1 to 4: the hand, the shoe, the table, a new round at each deal |
| 12 | Steps 5 to 7: turns, the dealer's rule, settling once |
| 4 | Step 8: the first round by hand |
| 8 | Steps 9 and 10: a double, then a split |
| 4 | Step 11, or another change from Go deeper |

Say early why a round is new at each deal. Write Hand.total, Round.current, Round.advance and Round.outcome in full, where people slip, and name the rest.

If time runs short, speak the house rules instead of writing them, but keep the trace. Then expect a push or two: surrender, insurance, many tables, a real shoe, or two calls at once. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing Ada and Ben did broke the design once.

1. Ben's A 5 7: a hand counts itself, aces as 1 first, then 10 once if it fits.
2. Ben's next card: a shoe with a list and a place.
3. Ada's second bet: a table that keeps the chips and checks each bet.
4. The deal: a new round from the bets and the shoe.
5. Ben's hit out of turn: the first hand not done acts.
6. Ben's 21: the dealer plays by a rule the round is handed.
7. Ada's tie: every hand is settled once, by the table.
8. The first round: traced by hand.
9. Ada's 11: a double, for exactly one card.
10. Ada's 8s: two hands in the old one's place, and no change to turns.
11. The house's rules: a dealer's rule class, and a ratio.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### Giving up a hand for half the bet {#surrender}

"Players may now give up a hand after the deal and get half the bet back. What changes?"

{{figure: twist-surrender}}

Hand gains a mark that it gave up. Round gains an action that sets it and ends the hand, and an outcome that returns half the bet, rounded down. The dealer needn't beat such a hand, so advance skips it.

Table and Blackjack gain one call each, allowed on the first two cards. Shoe, HouseRules, the dealer's rules and the turn order stay.

### A side bet against the dealer's blackjack {#insurance}

"When the dealer shows an ace, players may insure against a blackjack. Where does that go?"

{{figure: twist-insurance}}

Round gains a step between the deal and the first hand. When the dealer shows an ace, each seat may insure for up to half its bet, and the round looks for a dealer's blackjack only after that step.

Table keeps side bets apart from the hands' bets, and pays them 2 to 1 on a dealer's blackjack. Blackjack gains one call. Hand, Shoe and the dealer's rules stay.

### Many tables, and players who move {#many-tables}

"The casino runs many tables, and players move between them. What changes?"

{{figure: twist-many-tables}}

Chips move from the seat to a Player, kept by a Casino that also holds the tables. A seat points to a player, and the table's chip lookups go through it. Each table keeps its own shoe, rules and round, and Round and Hand stay. A player at two tables shares one pile of chips, so that pile needs a lock: something only one call can hold while others wait.

### Shuffled decks that run low {#real-shoe}

"The shoe should now be shuffled decks that are replaced when they run low. How?"

{{figure: twist-real-shoe}}

Only how a Shoe is made changes: some decks, shuffled with a seed, a number that fixes the shuffle so tests stay exact, and a cut point. Once the cut is passed, the table makes a fresh shoe before the next deal, never during a round. Round only calls draw, so it stays, and so does Hand.

### Two calls at once {#two-callers}

The tests make one call at a time. Say Ada's stand is sent twice by a double tap, while Ben waits on A 5.

{{figure: race}}

{{fig:race}} shows what goes wrong. Both calls pass the turn check before either acts. The first ends Ada's hand, and the second stands on Ben's A 5 without his say.

Each call runs on its own thread: one line of work the computer runs alongside others. So let one call in at a time, with one lock on Table, taken in every public method, views too. Without it, turn could read the list while a split is changing it.

```java
synchronized boolean stand(int seat) {
    if (acting(seat) == null) {
        return false;
    }
    // the rest of stand, as in step 7
}
```

```python
def stand(self, seat):
    with self.lock:  # threading.Lock(), made in __init__
        if self.acting(seat) is None:
            return False
        ...  # the rest of stand, as in step 7
```

In Java, synchronized on a method takes the object's lock for the whole call. In Python, `with self.lock` does the same for the lines under it.

{{figure: race-locked}}

{{fig:race-locked}} adds the lock. The second call waits, finds Ada no longer to act, and is refused. Round, Hand and Shoe need no lock, since only Table reaches them. The reference has none: its tests make one call at a time.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Write a file for each class, such as `table.py` or `Table.java`. Python keeps all the rules in `rules.py`, and the class the tests call in `solution.py`.

{{timeplan}}

Get a round of hit and stand right first, then the double and the split. The house's rules come last and should take minutes.

Write a demo that prints the first round call by call. Expect "where does the turn live?" (step 5), "who changes the chips?" (step 7) and "where does a new rule go?" (step 11).

### In an implementation round {#stage-by-stage}

The work comes in three parts, each adding to the last.

A round of hit and stand is steps 1 to 8. Its tests that catch people are a second bet, A 5 7 as 13, a blackjack at the deal, and a bust hand against a bust dealer. Double down and split is steps 9 and 10: a double on three cards, and split aces. House rules is step 11: a rule set during a round.
