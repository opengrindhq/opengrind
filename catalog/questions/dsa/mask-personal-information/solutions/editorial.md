## Split the email, keep the digits

Nothing here is hard to compute. The hard part is that two kinds of text come in, each has its own small rules, and one missed rule gives a wrong mask.

Start with the question that decides everything else: which kind is it? An email address always has an `@`, and a phone number never does. So look for that one character first, then handle each kind on its own.

There is no slow version to improve on here. The way to stay correct is to ask, for each kind, which parts of the text reach the answer. Everything else can go.

### The email address

Three parts survive: the first letter of the name, the last letter of the name, and the domain. The picture below cuts them out of the fourth example. Watch where the lowercasing happens: before the cut, on the whole address.

<figure data-figure="email"></figure>

That order prevents a common slip. If you lowercase only the name, the domain keeps its capitals. `MaRy@SHOP.co` would come out as `m*****y@SHOP.co`.

The stars need care too. Replacing each hidden letter with one star feels natural, and it even passes the first example. The picture below shows what it gives away.

<figure data-figure="always-five"></figure>

So the five stars are a fixed piece of text. The length of the name plays no part.

### The phone number

Only two facts about a phone number reach the answer: how many digits it has, and what its last four digits are. The separators are neither, so they go first.

The local number is always ten digits long, but the country code can have zero to three. So count from the end. Whatever is left in front of those ten digits is the country code. The picture below does this on the third example.

<figure data-figure="phone"></figure>

When exactly ten digits are left, there is no country code. Then the mask starts straight at `***-***-`, with no `+` and no dash in front.

The count must come after the cleaning. The next picture counts the same phone number too early, then at the right time.

<figure data-figure="count-early"></figure>

### Why it's correct

The `@` puts every valid text in exactly one of the two cases. In an email, each piece of the mask is either copied from its own place in the lowercase text or fixed. In a phone number, dropping the separators leaves the digits in their order. So the last ten are the local number, and the rest are the country code.

### Cost

Let `n` be the length of the text. We look for the `@`, then read the text a fixed number of times to lowercase it or to pick out the digits. That is O(n) time. The lowercase copy or the string of digits takes O(n) space.
