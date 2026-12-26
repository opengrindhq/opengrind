## Split, read each part, write

The date holds everything the answer needs, but no part of it is ready to copy except the year. The day has letters stuck to it, the month is a name, and some numbers are too short.

There is no slow way to beat here. Even the most direct solution reads about a dozen characters once and writes ten. You could write twelve `if` lines for the months, and it would run just as fast. So the insight below saves no time. It makes the code short and right for every date.

### Read the three parts

The insight is that the three parts always come in the same order, so each can be read by its own rule:

- **Day.** The number has one or two digits, but the suffix always has two letters. Drop the last two characters and read the rest.
- **Month.** Keep the twelve names in a list, in calendar order. The place of a name gives its number. Places start at 0, so add one.
- **Year.** It already has four digits. Copy it.

The picture below reads the first example. Watch the month: the list says 1 for `Feb`, and the table gets 2.

<figure data-figure="read"></figure>

### Write them at full width

Now put the year first, then the month, then the day. The month and the day need two digits each. A number below ten has only one, so put a `0` in front of it. A small helper does this for both.

<figure data-figure="write"></figure>

### Why it is correct

A valid date has exactly two spaces, so splitting always gives three parts. Every suffix has two letters, `st`, `nd`, `rd` or `th`, so dropping them leaves all the digits and nothing else. The twelve names are all different, so a month is found at one place only.

### Mistakes to avoid

**Writing plain numbers.** For `7th Jan 1945` this returns `1945-1-7`, and the answer is `1945-01-07`. Late dates such as `31st Dec 2100` hide the mistake.

<figure data-figure="no-zero"></figure>

**Taking the first two characters as the day.** This works from the 10th on. In `1st Dec 1950` it takes `1s`, and Python stops with an error. Some languages read the 1 and ignore the letter, so there the mistake stays hidden. Dropping the last two characters is right everywhere.

<figure data-figure="first-two"></figure>

**Forgetting to add one.** The list gives 0 for `Jan`, so January would become month `00`.

### Cost

The text has at most 13 characters and the list has 12 names. Both are fixed, so the time is O(1). The parts and the answer have a fixed size too, so the space is O(1).
