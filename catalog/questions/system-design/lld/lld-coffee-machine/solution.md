## The question {#question}

Model a coffee machine that makes drinks from a menu of recipes using water, milk, beans and sugar, and reports when an ingredient runs out. A customer picks a drink, pays, and the machine brews it. Walk me through the main classes, how a recipe is stored and checked against the stock, how the brewing steps are ordered, and how a new drink or a new ingredient could be added without rewriting the brewing code.

We'll follow one day at one machine. Nora runs it, and it has three drinks: an espresso, a latte and a mocha. In the morning she pours in 500 units of water, 50 of beans and 200 of milk.

{{figure: morning}}

{{fig:morning}} shows the machine before the first call; look at the amounts Nora pours in. Then the day goes like this:

1. Nora tries a mocha, then brews one espresso to test the machine.
2. She sets prices: 250 cents for an espresso, 350 for a latte and 400 for a mocha. Prices are whole cents, so 250 is 2.50.
3. Tom buys an espresso. Lia buys a latte, though her first try pays too little.
4. Nora puts the espresso up to 300, and Tom buys another.
5. Lia comes back for a second latte.
6. At closing Nora asks which ingredients are low, and why Lia's latte was refused. She adds milk, and Lia gets her latte after all.

Here's one problem to keep in mind. Late in the morning the machine holds 380 water, 18 beans and 50 milk. Lia orders a latte, which takes 30 water, 8 beans and 150 milk, and pays 400. The water and the beans are there; the milk isn't.

{{figure: short-latte}}

What does her order return, and how much water and how many beans are left? Can Nora be told why, without a second check that might disagree? Step 4 says why nothing is used, step 7 what Lia gets back and what is left, and step 10 why.

Your code is checked by a fixed set of tests: short programs that call the methods of one class, CoffeeMachine, one call at a time, and compare each answer with the expected one. The full list of calls is under "What we're building".

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a drink, and what are the units? | A name and how much of each ingredient it takes, in whole units. Any non-empty name is an ingredient, and one never restocked has 0. |
| What makes a recipe valid, and can a name be used twice? | A name, at least one ingredient, one amount above 0 for each, and no ingredient twice. A name already on the menu is refused, and the first recipe stays. A recipe is never edited or removed. |
| Does restock add to the stock or replace it? | It adds. An amount of 0 or less, or an empty name, is refused and changes nothing. |
| What if only some of the ingredients are there? | Then nothing is brewed and nothing is used, not even what is there. Exactly enough is enough. A drink not on the menu is refused too. |
| How are drinks priced and paid for? | In whole cents, 0 or more, for a drink on the menu; one with no price costs 0. An order needs the money to cover the price, and the stock the recipe. |
| Is a brew a sale, and what if a price changes? | Only an order sells. The money taken and the cups sold count the orders that succeeded. A sale keeps the price it was made at, and a new price affects only later orders. |
| When is an ingredient low? | When the owner has set a level for it, and its stock is at or below that level. One with no level set is never low. |
| What will change, and can two calls come at once? | Reports on the stock, and new drinks and ingredients. Design for one call at a time, and say what breaks with two. |

So we build a machine that brews a drink only when the stock covers all of it, sells it, and says what is low. A new drink or ingredient must be data, not new code.

These are the calls the tests make. Names are written the Java way here; Python spells them in snake_case, such as add_recipe.

| Call | Takes | Returns; when refused |
|---|---|---|
| addRecipe | a drink's name, a list of ingredients, a list of amounts | true; false |
| restock | an ingredient and an amount | true; false |
| stock | an ingredient | the units left, 0 if never stocked |
| brew | a drink | true; false |
| setPrice | a drink and a price in cents | true; false |
| order | a drink and the cents paid | the change, which may be 0; -1 |
| sales | nothing | the cents taken by every order so far |
| sold | a drink | the cups of it sold, 0 if none |
| setThreshold (step 9) | an ingredient and a level | true; false |
| lowIngredients | nothing | the low ingredients, sorted by name |
| missing | a drink | its short ingredients, sorted by name; empty for a drink not on the menu |

In addRecipe, amount number i goes with ingredient number i. A refused call changes nothing and never throws. A machine has a few dozen drinks and ingredients, so a loop over every ingredient is fine.

We leave out grinding, heating and pouring as real steps: a drink is a name and amounts. Cup sizes, cleaning, coins held in the machine, a screen and buttons are out too. Go deeper says what changes for each.

## Step 1: Write a drink down as amounts {#recipe}

Nora's menu starts with an espresso and a latte. She adds a mocha too, and it takes chocolate, an ingredient the machine has never used. We were told a new drink or ingredient mustn't need new brewing code.

> Think first: Nora adds a mocha with chocolate. What does that cost in code, and why?

{{fig:nouns}} lists the nouns in the prompt. Start with the drink, and ask what makes one drink different from another.

{{figure: nouns}}

Only how much of each ingredient it takes. That's plain data (values), not behaviour (things the object does).

| Option | Verdict |
|---|---|
| A class for each drink, Espresso and Latte, each brewing itself | Breaks: the classes differ only in their amounts, and the mocha is a new class, which is new code |
| One Drink class with a field for each ingredient | Breaks: chocolate is a new field, an edit to the class, and every check repeats a line per field |
| A name and a map from ingredient to amount | Our pick |

A map is a lookup from a key to a value, here from an ingredient's name to the amount the drink takes. In Java a HashMap, in Python a dict. So a Recipe is a name and that map, and it has no method that brews. An ingredient is just its name, a word such as water or chocolate.

A drink and its recipe are the same thing here, so one class holds both. We treat a recipe as never changed: nothing writes to it after it is made. That makes it a **value object**: an object known only by what it holds, and never changed after it is made.

{{figure: drinks}}

{{fig:drinks}} writes the three drinks as values of one class. The espresso takes water 30 and beans 8. The latte takes those plus milk 150. The mocha takes water 30, beans 8, milk 100 and chocolate 20. Look at the mocha's last cell: chocolate is only one more key in one map.

Two lists side by side, names and amounts, work at a cost; that's how addRecipe hands them in. Finding milk means a search, and nothing stops milk appearing twice.

This is the class map. It grows with each step; the newest box is the one to look at.

{{figure: map@recipe}}

The cost: a recipe can't do anything special for one drink. A drink made in steps is in Go deeper.

A recipe can be written down. Nothing yet refuses a bad one, or keeps the good ones by name.

## Step 2: Let only good recipes onto the menu {#menu}

Nora's requests are not all good. A flat white lists milk twice. A tea takes 0 water, and an americano names two ingredients and one amount. A second latte comes under a name already taken.

> Think first: A flat white lists milk twice, at 100 and at 50. Where is it refused, and what would go wrong if it weren't?

A request comes in as a name and two lists. Recipe.of turns it into a recipe, or gives none when it isn't valid. Recipe.of reads as "a recipe of these amounts". It is a static method, one called on the class itself, before any recipe exists. None is Python's word for no object; Java's is null.

Recipe.of refuses an empty name, no ingredients, or lists of different lengths. It also refuses an empty ingredient name, an amount of 0 or less, or an ingredient already in the map.

{{code: Recipe.of}}

That's the only place a request is checked. So every recipe that exists is a good one, and nothing checks it again. The map makes the last check easy: milk is either a key or it isn't.

Letting the later milk win breaks: we were told the request is refused, and nobody can say which amount Nora meant. Checking each recipe again at every brew works at a cost: a repeated check can drift, because one copy gets fixed and the other doesn't.

The good recipes go onto a Menu, which keeps them in a map by drink name. Its add puts a name in once and refuses it after, leaving the first recipe as it was. Its find looks a recipe up by name, or gives none.

{{code: Menu.add}}

{{code: Menu.find}}

{{figure: door}}

{{fig:door}} takes Nora's requests in turn. Look at the last column: who decides each one. Menu.add says true to the first three. It says false to the second latte, with water 50 and milk 200, though that is a good recipe: the name is taken. The latte still takes water 30, beans 8 and milk 150.


Recipe.of refuses the rest and gives no recipe. CoffeeMachine's addRecipe (the call the tests make) runs Recipe.of, then Menu.add, and returns false for every refusal here. Step 5 shows the wiring.

{{figure: map@menu}}

The cost: a refused request says only false, not which check failed. The reason is easy to add.

The menu knows what each drink takes. Nothing yet knows what the machine holds.

## Step 3: Give the amounts one owner {#stock}

In the morning Nora pours in 500 water, 50 beans and 200 milk. Something must hold those amounts and add to them. It must also say that chocolate, which nobody has poured in, is 0.

> Think first: Nora pours in milk twice, 200 and then 50. What does the stock say, and which class may change it?

| Option | Verdict |
|---|---|
| A field for water, one for milk, one for beans | Breaks: the mocha's chocolate needs a new field, an edit to the class |
| Amounts kept in each recipe, or in the menu | Breaks: the latte and the espresso share the water and the beans, so each keeps a copy. A brew of one doesn't lower the other's copy, and the copies drift apart |
| One map from ingredient name to units, in one class | Our pick |

A Stock keeps the units left of each ingredient, in a map named levels. It's the only class that holds an amount, so everyone who wants to know asks it.

add, which CoffeeMachine exposes as restock, adds to what is there. An amount of 0 or less, or an empty name, is refused and changes nothing.

{{code: Stock.add}}

level reads an amount. An ingredient never restocked reads 0, so no list of ingredients is needed up front. Any name is welcome, so chocolate needs no change here either.

{{code: Stock.level}}

{{figure: pantry}}

{{fig:pantry}} runs the morning, a call a row. Look at the refused calls: milk 0, milk -5 and an empty name with 10 return false, and nothing moves. Chocolate, never restocked, reads 0. Milk poured in twice, 200 and then 50, would read 250.

Letting restock set the amount breaks: we were told it adds. Refusing to read an ingredient nobody restocked breaks too: one never restocked has 0 units.

{{figure: map@stock}}

The cost: a name spelt two ways is two ingredients. Nothing here can tell.

The stock can be filled and read. Nothing yet uses any of it, and Nora's mocha needs chocolate she doesn't have.

## Step 4: Take a whole recipe or nothing {#take}

Nora tries a mocha. The water, beans and milk are there, but no chocolate. Lower each ingredient as you reach it, and the milk is down to 100 before the chocolate is found short.

> Think first: The mocha is short only of chocolate. What has changed in the stock when the brew returns false?

{{figure: as-you-go}}

{{fig:as-you-go}} lowers the mocha in the recipe's order. Look at the last row: 500 minus 30 leaves 470 water, 50 minus 8 leaves 42 beans, and 200 minus 100 leaves 100 milk.

| Option | Verdict |
|---|---|
| Lower each ingredient as you go, and stop at the first one short | Breaks: the refused mocha has used 30 water, 8 beans and 100 milk |
| Lower as you go, and put them back when one is short | Works at a cost: every way out needs its undo, and one forgotten leaves the stock wrong |
| A yes-or-no check, then lower | Works at a cost: right for the brew, but when the mocha is refused nothing says it was the chocolate |
| A list of what is short; lower only when it is empty | Our pick |

Check first, then change. shortfall goes through the recipe and lists every ingredient whose level is below what the recipe needs, sorted by name.

{{code: Stock.shortfall}}

take asks for that list. If it isn't empty, take returns false and lowers nothing. If it is, take lowers every ingredient by its amount.

{{code: Stock.take}}

Below, not at or below: exactly enough is enough. So a brew is **atomic**: done whole or not at all as far as one caller at a time can see, and a refused one leaves nothing to put back. Two callers at once is the last case in Go deeper.

A list costs a little more than a yes or no, since it never stops early. A recipe holds a few ingredients, and the list says which one was short.

{{figure: take}}

{{fig:take}} checks every line before anything changes. Look at the right-hand column. The mocha is short of chocolate, so take is false, and the stock still says 500, 50 and 200. The espresso is short of nothing, so water drops to 470 and beans to 42.

Brewing only when each level is above the need breaks the exact case: exactly 30 water and 8 beans must make an espresso and leave 0 of each. The next is refused, short of beans and water. Using what is there to make a weaker mocha breaks too: nothing is used unless every ingredient is covered.

{{figure: map@take}}

The cost: the recipe is read twice when it is taken, once to check and once to lower. Step 7 meets the same check again, in Lia's second latte.

The stock can take a recipe. But a brew is called with a drink's name, and the recipe lives on the menu.

## Step 5: Join the menu and the stock at a small desk {#desk}

Nora brews an espresso by its name. The recipe is on the menu, and the amounts are in the stock. Neither knows the other, and the tests call one class, CoffeeMachine.

> Think first: Nora brews an espresso by its name. Which class finds the recipe, which takes it, and which joins them?

| Option | Verdict |
|---|---|
| The menu asks the stock | Works at a cost: the menu now holds recipes and also knows what the machine has left, two jobs in one class |
| The stock finds the recipe by name | Works at a cost: the stock would need the menu, and the class that owns the amounts would know about drinks |
| CoffeeMachine joins them itself | Works at a cost: right today, but the class every call passes through now holds a rule, and every new way to make a drink lands in it |
| A small desk handed the menu and the stock | Our pick |

An OrderDesk is handed the menu and the stock when it is made, and holds them without owning them. Its brew finds the recipe, or returns false, then asks the stock to take it.

{{code: OrderDesk.brew}}

The menu never touches the stock, and the stock never learns a drink's name. A brew method on Recipe works at a cost: the recipe then needs the stock, and is no longer plain data. A desk with its own copy of the menu breaks: a recipe added later would be on one menu only.

The tests call CoffeeMachine. It makes the menu, the stock and the desk once, and passes each call on. addRecipe builds a recipe with Recipe.of and hands it to the menu.

{{code: CoffeeMachine.addRecipe}}

That is wiring, not a check: Recipe.of is still the only place a request is checked. restock and stock go straight to the stock, and brew to the desk.

{{code: CoffeeMachine.brew}}

CoffeeMachine has no rule of its own. It is a **facade**: one small class in front that passes calls on, so the classes behind it can change.

Its stock lives in a field named pantry. In Python a field and a method share one namespace, so a field called stock would hide the method called stock.

{{figure: brew-path}}

{{fig:brew-path}} numbers Nora's test espresso, from the front to the stock and back. Look at the numbered arrows: the call goes down from CoffeeMachine to Stock, and the true comes back up at 5 and 6, with water 470 and beans 42. For a tea, the desk finds no recipe and says false; the stock is never asked. For the mocha, the stock refuses: false.

{{figure: map@desk}}

The cost: every call now passes through one more class, the front, and a brew through two.

The machine brews, for free. Tom wants to pay for his espresso, and nothing knows what it costs.

## Step 6: Keep each price beside its recipe {#prices}

Tom wants an espresso and holds out 300 cents. Nora says it costs 250. Nothing in the machine knows that.

> Think first: The espresso's price goes from 250 to 300. Which class changes, and why not the recipe?

A price is what the house charges, not what a drink takes, and it changes while the recipe doesn't.

| Option | Verdict |
|---|---|
| A price field on Recipe | Works at a cost: a recipe never changes, so a new price would mean a new recipe, or a recipe that changes after all |
| A separate PriceList class | Works at a cost: a second class that must ask the menu, for every price, whether the drink exists |
| A second map in the menu, beside the recipes | Our pick |

The menu already says what is offered, so it gains a second map, prices, from drink name to cents. Its setPrice takes 0 or more for a drink on the menu, and replaces the old price.

{{code: Menu.setPrice}}

priceOf reads it, and a drink with no price costs 0. CoffeeMachine's setPrice passes the call to the menu.

{{code: Menu.priceOf}}

{{figure: prices}}

{{fig:prices}} fills the price map beside the recipes. Look at the tea's row: it has no recipe, so a price of 100 for it returns false. So does espresso at -1. Later the espresso goes to 300, and the old price is gone.

Refusing to sell a drink until it has a price breaks what we were told: one with no price costs 0. Allowing a price for a drink not yet on the menu breaks it too. A price of 0 is a real price: an order for 0 still sells a cup.

{{figure: map@prices}}

The cost: the menu holds two maps that must agree on names. Only setPrice writes the second, and it checks the first.

Every drink has a price. Nothing yet takes Tom's money, gives his change, or counts the sale.

## Step 7: Check everything, then sell {#order}

Lia pays 300 for a latte, short of its 350. Then she pays 400. Later she pays 400 again, and the milk is short. Each order must sell one cup and count it, or change nothing.

> Think first: Lia pays 400 for a latte, and the milk is short. What does she get back, and what has changed in the machine?

The desk sells a cup in a fixed order:

1. Find the recipe. With none, return -1.
2. Read the price.
3. Compare the money. Too little, and it returns -1; the stock is never asked.
4. Ask the stock to take the recipe. Refused, -1.
5. Write the sale, at the price read in 2.
6. Return the change: the money paid minus the price.

{{code: OrderDesk.order}}

take is the one call that both checks and changes, so every other check comes before it.

| Option | Verdict |
|---|---|
| Write the sale, then ask the stock | Breaks: Lia's refused latte would be counted as sold, and the money taken would not match the cups made |
| Take the stock, then check the money | Breaks: Lia's 300 would use up a latte's water, beans and milk before it was refused, and the stock would need an undo |
| Every check first, then take, then write the sale | Our pick |

{{figure: order}}

{{fig:order}} puts the day's orders against the checks, top to bottom. Look at where each refused one stops.

The sale goes in a new class, Sales, which the desk is now handed too. It keeps the money taken, in a field named revenue, and a map of cups sold by drink. record adds the price and one cup.

{{code: Sales.record}}

total reads the money, and count the cups of one drink, 0 for one never sold. CoffeeMachine's order goes to the desk. Its sales and sold go to Sales, kept in a field named till (a shop's cash drawer), for the same reason as pantry.

The call sales returns the takings, the cents taken by every order so far. Nora's test espresso left 470 water and 42 beans, so Tom's order starts there:

| Order | Returns | Stock left (water, beans, milk) | The takings |
|---|---|---|---|
| Tom, espresso, pays 300 | 50 | 440, 34, 200 | 250 |
| Lia, latte, pays 300 | -1 | 440, 34, 200 | 250 |
| Lia, latte, pays 400 | 50 | 410, 26, 50 | 600 |
| Nora sets espresso to 300 | true | 410, 26, 50 | 600 |
| Tom, espresso, pays 300 | 0 | 380, 18, 50 | 900 |

Later, Lia's second latte returns -1 with the milk short, and 380 water and 18 beans stay. Step 8 plays the whole day.

{{figure: takings}}

{{fig:takings}} sets the price written at each sale beside today's prices. Look at the bottom row. Tom's first espresso sold at 250, Lia's latte at 350, and his second at 300, after Nora's change. 250 + 350 + 300 is 900. Working the takings out later from today's prices breaks: two espressos at 300 and a latte make 950.

Counting a brew as a sale breaks too: Nora's test espresso was never paid for, and brew never reaches Sales.

{{figure: map@order}}

The cost: the desk now joins three parts. Sales keeps only two numbers per sale, the money and the cups. A report of money by drink, or a list of every sale, would need it to keep more.

Every order is right on its own, but nobody has played the whole day through.

## Step 8: Play the day's orders by hand {#trace}

Lia's second latte is refused while 380 water and 18 beans sit in the machine. Only playing the whole day in turn shows that the refusal moved nothing, and that the takings still say 900.

> Think first: Tom's second espresso is paid with exactly 300. What comes back, and what do the takings and sold say after it?

Doing this by hand is called tracing. Run every call from the first price to the last order. After each, say what it returned, the water, beans and milk, and the takings.

{{figure: trace}}

{{fig:trace}} is the day, a call a row. Look hard where code usually goes wrong:

- A refused order changes nothing: Lia's 300, her second latte, and the tea.
- Change of exactly 0 is a sale. Tom's second espresso returns 0, and the takings reach 900, with 2 espressos sold. -1 means nothing was sold.
- Lia's second latte is refused for the milk, and its water and beans stay.


The cost: a few minutes of the interview. It finds a mistake while it is cheap to fix.

The machine brews and sells correctly. Nora still can't see that the milk is low, or why Lia's latte was refused.

## Step 9: Watch the levels without copying them {#low}

At closing Nora wants to know which ingredients are running low. Beans count at 20 or less, milk at 50 or less, and water at 100 or less. Sugar, which she has never had, counts when it is empty.

> Think first: Lia's last latte drops the beans to 10, and nobody tells the watch. How does low know?

Nora asks two things: what is low, and why a drink can't be made. This step answers the first. The level at or below which an ingredient counts as low is its **threshold**.

| Option | Verdict |
|---|---|
| Thresholds inside the stock | Works at a cost: the class that owns the amounts gains a second job, a rule only the owner reads |
| A watch that keeps a copy of each level, updated on every take | Works at a cost: two copies of the amounts, and every place that changes stock must remember to tell the watch |
| A watch that keeps only thresholds, and asks the stock each time | Our pick |

Thresholds go in a new class, LowStockWatch, kept apart from the amounts, in a map from ingredient to level. Its set gives an ingredient its threshold, 0 or more, and replaces the old one. An empty name or a negative level is refused.

{{code: LowStockWatch.set}}

low is handed the stock on each call. It keeps the watched ingredients at or below their threshold, sorted by name.

{{code: LowStockWatch.low}}

The watch stores no level, so a sale needn't tell it anything. CoffeeMachine's setThreshold goes to the watch, and lowIngredients hands the watch the stock.

{{figure: watch}}

{{fig:watch}} puts the thresholds beside the levels. Look at the last column as each frame changes one thing:

| What happens | low says |
|---|---|
| Thresholds: beans 20, milk 50, water 100, sugar 0 | beans, milk, sugar |
| 200 more milk, so 250 | beans, sugar |
| The beans' threshold down to 10 | sugar |
| Lia's latte sells; beans drop to 10 | beans, sugar |

At the end nobody told the watch about Lia's latte, yet it sees the beans at 10.

Only below the threshold breaks: at or below, so milk at 50 is low. A default for every ingredient breaks, since one with no threshold is never low. Leaving sugar out breaks too: never stocked reads 0, at its threshold of 0.

{{figure: twist-alerts@low}}

{{fig:twist-alerts}} shows what Nora's request touches so far. Look at the highlighted boxes: the new class and two calls on CoffeeMachine.

{{figure: map@low}}

The cost: each call to low reads the stock once for every watched ingredient, a few dozen at most.

Nora can see the milk is low. She still can't ask why Lia's latte was refused.

## Step 10: Name what a drink is short of with the same check {#missing}

Lia's second latte was refused, and Nora asks why. A second check written for her could disagree with the one that refused the latte.

> Think first: Lia's latte was refused. How does Nora learn why, and why can the answer never disagree with the refusal?

There is no second check. The desk's missing finds the recipe and asks the stock for its shortfall, the very list take refuses on.

{{code: OrderDesk.missing}}

So missing names exactly what made the brew or order fail, sorted by name. It is empty exactly when a drink on the menu can be made, and empty for a drink not on the menu. CoffeeMachine's missing passes the call on.

{{figure: one-check}}

{{fig:one-check}} follows Lia's latte. Look at the one list in the middle: take reads it to refuse, and missing reads it to answer.

Back at closing, before Nora adds milk, missing says milk for the latte, and chocolate and milk for the mocha. It says nothing for the espresso, or for tea, which isn't on the menu. After the 200 milk, the latte says nothing.

The list chosen at step 4 pays here: Stock doesn't change at all. A second loop in the desk works at a cost: two copies of one rule. If one says at or below and the other below, they disagree on exactly enough.

Naming only the first short ingredient breaks. The mocha is short of chocolate and milk, and we were told every one, sorted by name.

{{figure: twist-alerts}}

{{fig:twist-alerts}} is now whole. Look at the highlighted boxes: OrderDesk gains missing, and CoffeeMachine its third call.

{{figure: map@missing}}

The cost: nothing new is stored, only one method on the desk and its pass-through on the front, a method that only passes the call on.

This is the final design.

## The final design {#final}

{{figure: map}}

Read it from the top. CoffeeMachine passes every call on, and OrderDesk joins the menu, the stock and Sales for one brew or sale. LowStockWatch asks the stock about its thresholds.

{{figure: first-order}}

{{fig:first-order}} is Tom's first espresso, through every class. Look at the order of the classes it touches: front, desk, menu, stock, sales.

{{figure: closing-check}}

{{fig:closing-check}} is Nora's check at closing, before she adds milk. Look at the three levels at or below their thresholds.

Each class has one job, and each rule has one home. A new drink is one more call to addRecipe, and a new ingredient is one more name in it: neither touches the code. The whole-or-nothing rule lives in Stock.take, and the list of what is short in Stock.shortfall, each written once.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: units, valid recipes, exactly enough, what's refused |
| 15 | Steps 1 to 5: recipes, the menu, the stock, take and the desk |
| 12 | Steps 6 to 8: prices, the order's checks, and the day traced |
| 8 | Steps 9 and 10: what is low, and what a drink is short of |
| 5 | A change from Go deeper, or two orders at once |

Say early that a recipe is data, and that the stock takes a whole recipe or nothing. Write Stock.take and OrderDesk.order in full, and name the rest.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing that happened in Nora's day broke the design once.

1. The mocha's chocolate: a recipe is a name and a map, not a class.
2. Nora's bad requests: Recipe.of checks once; Menu.add refuses a taken name.
3. The morning restock: one Stock owns every amount.
4. The refused mocha: list what is short, and lower only when nothing is.
5. A brew by name: a desk joins the menu and the stock, behind a thin front.
6. Tom's 300 cents: prices in a second map on the menu.
7. Lia's orders: every check, then take, then the sale.
8. The day traced: a refusal moves nothing.
9. Closing: thresholds in a watch that asks the stock.
10. Lia's refused latte: missing reads the list take refuses on.


Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### Small, medium and large cups {#sizes}

"Drinks now come in small, medium and large cups, using one, one and a half and two times the recipe. What changes?"

{{figure: twist-sizes}}

A size is a multiplier on the recipe, not a new recipe. The calls brew, order and missing take a size, and the desk hands a scaled recipe to the same take. Without the size, missing answers for the wrong cup. Round up, so a cup never takes less than its share, and use the same rounded amounts for the check and the lowering. Price per size is a second multiplier in Menu.priceOf. Stock, take, shortfall and the watch stay.

### A drink made in steps that can fail {#steps}

"A drink has steps in order, such as grind, heat and pour, and the machine can fail at one. What changes?"

{{figure: twist-steps}}

This answers the prompt's "how the brewing steps are ordered". A recipe gains its steps, as data: addRecipe takes the steps, so CoffeeMachine changes too. The desk runs them. Check the stock first, run the steps, then take the stock once at the end, so a failed step has used nothing. Menu, Sales, Stock and the watch stay.

### Cleaning after 50 cups {#cleaning}

"After 50 cups the machine must be cleaned before it brews again. Where does that go?"

{{figure: twist-cleaning}}

A count of cups since the last clean lives in one small part, which the desk asks before it brews or sells, so both get the rule. A new call cleans and sets it back to 0. A refused request counts no cup. Recipe, Menu, Stock and Sales stay.

### Paying with coins the machine must give back {#coins}

"The machine takes coins and must give change from the coins it holds. How would you add that?"

{{figure: twist-coins}}

The coins become a stock too, counted by value, with the same whole-or-nothing rule. The desk plans the change and checks the ingredients before it lowers either, so an order that can't give change changes nothing. Making change from coins may need a search, not just the largest coin first. Recipe, Menu, the watch and the ingredient stock stay.

### Two orders at once {#two-callers}

Suppose the machine took orders from two phones at once. Each call then runs on its own thread: one line of work running at the same time as another.

{{figure: race}}

In {{fig:race}}, the machine has 10 beans and plenty of water, and Tom and Lia order an espresso at the same moment. Look at the two checks that both read 10 beans before either lowers them. So both sell, and the beans read 10 minus 8 minus 8, which is -6.


Sales.record can lose an update too. revenue += price is three steps: read the total, add the price, write the total. If two threads read 600 together, both write 600 plus their own price, and one sale is lost.

Python's global interpreter lock (a lock inside Python itself that lets one thread run Python code at a time) doesn't stop this. A thread can be paused between any two of those steps, or between the check and the lowering.

The fix is a lock: it lets one call in at a time, and the others wait until it lets go. Take one lock in every public method of CoffeeMachine.

```java
public synchronized int order(String drink, int paid) {
    return desk.order(drink, paid);
}
```

```python
def order(self, drink, paid):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        return self.desk.order(drink, paid)
```

{{figure: race-locked}}

{{fig:race-locked}} runs the same two orders with the lock. Look at where Lia's order waits. Tom's takes the lock, takes 8 beans and lets go, leaving 2. Lia's waited, then finds only 2 beans and gets -1.

Java's synchronized holds the lock for the whole call; Python's with, for the lines under it. The reads need it too, or lowIngredients could see an order half lowered. No public method calls another, so no call waits for a lock it already holds (a thread that waited for a lock it already held would wait forever). The classes behind CoffeeMachine are reached only through it, so they need no lock.

The tested reference has no lock: its tests make one call at a time.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Each language keeps the seven classes in seven files; Python's CoffeeMachine is in `solution.py`.

{{timeplan}}

Get recipes, the stock and take right first, then prices and orders, the report last, and leave time for a demo of the day's orders.


Expect "where does the whole-or-nothing rule live?" (step 4), "why isn't a recipe a class?" (step 1) and "what does a new ingredient cost?" (steps 1 and 3).

### In an implementation round {#stage-by-stage}

Brewing is steps 1 to 5, sales steps 6 to 8, and the report steps 9 and 10.

The tests that catch people: an ingredient twice, a taken name, a restock of 0, exactly enough, and a refused brew that moved nothing. Then a price of 0, a brew that isn't a sale, and a price changed after a sale. Last, a level at its threshold, sugar never stocked, a threshold replaced, and missing sorted.
