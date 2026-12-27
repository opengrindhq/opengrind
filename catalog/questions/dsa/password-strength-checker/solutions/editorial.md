## Check each rule in turn

None of the five rules is hard alone. The mistakes come from their exact words: "fewer than", "all" and "anywhere inside".

Each password is judged on its own, so we take them one at a time. For each one we ask five yes-or-no questions. One yes makes it weak. Five times no makes it strong.

### All of one kind

Three rules start with "all": all digits, all lowercase, all uppercase. An "all" rule fails as soon as one character doesn't fit. So read from the left and stop at the first misfit. If the end is reached without one, the rule fires.

The picture below asks the three questions about both passwords of the third example. In each row, watch for the red box.

<figure data-figure="one-kind"></figure>

`HELLO1` is the one to remember. Five of its six characters are uppercase, but the digit at the end is enough. A password that mixes any two kinds passes all three rules.

### All five rules together

The length rule is one comparison. For the last rule, look for each common word inside the password. This is called a substring search. Every language has one built in, and it tells you where the word starts.

The picture below runs all five rules on the fourth example, one password a step. The last password is the first one where a common word is found.

<figure data-figure="five-rules"></figure>

`Kv9mQ` and `Kv9mQz` differ by one character, and that decides the label. Six characters is not fewer than six.

### Why it's correct

The code asks exactly the five questions of the task and joins the answers with "or". The order of the questions can't matter, because no rule cancels another. An empty password needs no special case: it is too short.

Python's own `isupper` is a trap. It skips the digits, so it calls `ABC123` uppercase, and the test `upper-with-digits` fails. The rule says all characters, so check every character.

Lowering the case before the search is another trap. It finds `admin` in `ADMIN42xY`, which is strong in the test `word-case`.

### Cost

Say there are P passwords of up to L characters, and W common words. The three "all" rules read a password at most three times. The word rule may look for every word in every password, and that is most of the work. With words this short, one search takes about L steps, so the time is O(P · W · L). At the limits that is about 30 million steps.

The labels take O(P) space. Nothing else grows with the input.
