## Put a dot before each group

We write the digits from left to right, but the groups are counted from the right. So when we reach a digit, how do we know whether a dot belongs in front of it?

One way is to avoid the question. Start at the end of the text, step back three digits, and insert a dot. Repeat until three or fewer digits are left in front. This is correct, but text has no gap to drop a dot into. Each insert builds the whole text again. For `d` digits that is about `d / 3` dots, each copying up to all the characters, so O(d²) time.

We can place every dot in one pass instead. **After the first digit, a group starts at a digit when the digits from it to the end split into threes with none over.** Call that count `remaining`. Call what is left after taking threes `over`, which is `remaining % 3`. When `over` is 0, write a dot, then the digit.

The picture below runs this on `1234567`. Watch the brace: a dot appears only when it covers 6 digits, and then 3.

<figure data-figure="place-dots"></figure>

With at most 10 digits here, one pass saves almost nothing you could measure. It does keep the code to a single test per digit.

### Why it is correct

Every group after the first has exactly three digits. So from the start of any of those groups to the end, the count is a multiple of three. From inside a group, 1 or 2 digits finish that group first, so `over` is 1 or 2. So after the first digit, the test is true at every group start and nowhere else.

The first digit is the exception. A group always starts there, short or full, but nothing comes before it to separate. That is what the check `i > 0` is for.

### Two ways to get it wrong

**Cutting from the left.** Slicing text from the left feels natural. But only the first group may be short, and this leaves the short one at the end. On `left-grouping-trap`, `1234567` becomes `123.456.7`.

<figure data-figure="cut-left"></figure>

**Forgetting the first digit.** This mistake hides, because `4500` and `1234567` still come out right. It shows only when the first group is full, with 3, 6 or 9 digits in all. On `leading-dot-trap`, `123456` becomes `.123.456`.

<figure data-figure="extra-dot"></figure>

Small numbers need no special case. For `0` there is one digit, and it is the first, so the text is `0`. For `999` the only digit with none over is the first one, so there is no dot.

### Cost

Each of the `d` digits is read once and copied once, so this is O(d) time. The text to return holds the digits and about one dot for every three of them, so it takes O(d) space.
