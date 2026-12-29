## Apply each shift in turn

Each move changes the word the next one works on. So it seems every move must be made, one after another.

Making one move is easy. A right move by 2 takes the last 2 letters and puts them in front. That is one cut and one swap of the two pieces.

An amount can be larger than the word. But moving a word of `n` letters by `n` places brings every letter back where it was. That is a full turn, and it changes nothing. So only `k = amount % n` places count, the remainder after dividing by `n`.

The picture below makes four moves on `abcdef`. Watch the blue `a`, and read each line onward from it.

<figure data-figure="each-move"></figure>

The answers are correct, but every move writes the whole word again. With 100,000 letters and 100,000 moves, that is 10 billion letters written. The time is O(n × m) for `m` moves, and each new word takes O(n) space.

## Net shift, then one rotation

Look at the lines of that picture again. Starting from `a` and going round, every line reads `a b c d e f`. A move never changes who follows whom. It only changes where `a` stands.

So we don't need the word while we read the moves. We need one number: how far right everything has moved so far. A right move adds its amount, and a left move takes it away. This total is called the net shift.

The picture below reads the same four moves. Its grid lays out the totals six to a line, so each column holds totals that are full turns apart. Compare the column at each step with the place of `a` in the first picture.

<figure data-figure="one-total"></figure>

The total ends at -10, which means 10 places left. We want the same result as a plain right move, between 0 and `n - 1`. The picture below finds it in the same column, then makes the one cut.

<figure data-figure="one-cut"></figure>

### Why it's correct

Every letter moves by the same amount in every move, so the moves on one letter add up. Going round the end only takes away or adds a full turn of `n`. That leaves the total's column as it was, so the final place depends on nothing but the column.

### The trap: a negative remainder

In Python, `-10 % 6` is 2, which is what we want. In C++, Java and JavaScript it is -4, because `%` keeps the minus sign. Cutting with -4 puts the cut outside the word.

The small test `two-letters-left` shows it. The word is `ab` with one left move by 1. A remainder of -1 leaves the word as `ab`, or stops with an error in some languages. The answer is `ba`. Writing `((net % n) + n) % n` is right in all four languages.

The total also needs room. It can reach 100,000 × 1,000,000,000, far past what a 32-bit integer holds. Use `long long` in C++ and `long` in Java.

### Cost

Reading the moves is one addition or subtraction each, and the word is written once. That is O(n + m) time. The new word takes O(n) space, and the total is a single number.
