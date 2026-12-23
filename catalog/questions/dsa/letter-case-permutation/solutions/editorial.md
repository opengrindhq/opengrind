## Grow the answers one character at a time

Each letter picks its case on its own, so the answers mix cases in many ways. Writing them out by hand, it is easy to miss one or list one twice.

So don't think about whole strings. Take one character at a time and ask what it can be.

- A letter can be lower case or upper case: two choices.
- A digit can only be itself: one choice.

Now suppose you have every answer for the characters seen so far. If the next character is a letter, each of those answers grows into two. If it is a digit, each one takes the digit and the count stays the same.

That is the whole method. Start with a list holding one empty string. For each character, build a new list from the old one.

The picture below runs this on `"Q7w"`. Each step fills one column. Watch how many lines leave each box: two at a letter, one at the digit. The `Q` is upper case in the input, but it still gets both choices.

<figure data-figure="grow"></figure>

### Why nothing is missed or repeated

Take any answer, such as `Q7w`. It names one choice at each letter: upper case, then lower case. Those choices lead along exactly one path. The method follows every path once, so each answer appears exactly once.

So the number of answers is easy to say before you run anything. With `L` letters there are 2^L, because each letter doubles the count and digits leave it alone.

### The traps

A digit offers no choice, but it still belongs in every answer. The picture below runs a version that stops when it meets a digit. Green boxes are reached and crossed ones never are.

<figure data-figure="digit-stops"></figure>

On `"1234"` that version also returns nothing. The right answer is `["1234"]`: a string with no letters is its own only answer. The test `digits-only` catches this.

The opposite slip is to give a digit two choices as well. Its lower case and upper case are the same, so every answer after it is listed twice.

Another slip is to return only the all-lower-case and all-upper-case strings. Letters don't have to agree, so `b2C` and `B2c` are answers too. The test `mixed-trio` catches this.

### The recursive version

The same tree can be walked one path at a time. A function adds one character, calls itself for the next, then tries the other case. This is backtracking, and interviewers often expect it. It finds the same answers, but holds only one unfinished string at a time.

### Cost

There are at most 2^L strings in the list, each with at most `n` characters. So the space is O(2^L × n), which is the size of the answer itself.

Each of the `n` passes writes the whole list again, so the time is at most O(2^L × n²). When every character is a letter, the list doubles at every pass. The last pass then outweighs all the ones before it, and the time is O(2^n × n).

No method can avoid the 2^L, because that many answers must be written out. Here `n` is at most 12, so there are never more than 4,096.
