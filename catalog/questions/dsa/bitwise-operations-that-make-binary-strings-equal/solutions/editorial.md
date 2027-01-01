## Search every string the moves can reach

One move is easy to work out. What's hard is that moves can follow each other for ever, so you can't tell when to give up.

But there are only 2ⁿ binary strings of length `n`. So try every move on `s`, then every move on each new string, and remember the strings already reached. Keep the strings still to be tried in a queue, a line where new ones join at the back. Return `true` if `target` turns up, and `false` when the queue is empty.

The picture below asks whether `111` can become `000`. Watch which string is never reached.

<figure data-figure="search"></figure>

This is correct, because it follows every move from every string it reaches. But it is far too slow. Each extra position doubles the strings, and each string has about n² moves that take n work each. That is O(2ⁿ × n³) time and O(2ⁿ × n) space.

The search does show a pattern. It reached every string that holds a 1, and never the one that holds none.

## Keep one 1 and fix the other positions

To see why, look at what one move does. A pair of positions can hold only four kinds of values.

<figure data-figure="one-move"></figure>

Two facts come out of these rows:

- **The last 1 can't be lost.** If the pair holds a 1, position `i` holds a 1 after the move. If it holds none, nothing changes. So a string with a 1 never becomes all 0s, and a string of all 0s never changes.
- **A 1 can flip any other position.** When `s[i]` is 1, OR leaves it at 1, and XOR flips `s[j]`.

The second fact lets us build `target`. Pick a position where `target` has a 1, and call it the keeper. If `s` has a 0 there, one move brings a 1 in. Then go round the other positions, and flip each wrong one with a single move. The keeper is always `i`.

The picture below runs this on the fourth example. Watch the blue keeper: it gets its 1 first, and no later move changes it.

<figure data-figure="fix"></figure>

The keeper must be a place where `target` needs a 1, since its 1 stays there. The order inside a move matters too. With the keeper as `j`, XOR clears it whenever the other position holds a 1. On `s = "10"`, `target = "01"` that mistake ends at `10` and returns `false`, but the answer is `true`.

If the strings are equal, no move is needed. If they differ and either one has no 1, the first fact says `false`. Otherwise the moves above always work.

The bits are kept in a list and each position is visited once. That is O(n) time and O(n) space.

## Equal strings, or both contain a one

The question asks only whether the moves exist, not what they are. We now know they exist whenever both strings have a 1. So we don't need to make them.

The picture below gives the answer for each of four cases: whether `s` has a 1, and whether `target` does.

<figure data-figure="four-kinds"></figure>

Two checks cover every cell. If `s == target`, return `true`. Otherwise, return `true` only when both strings contain a 1.

### Why the equality check is needed

Two strings of all 0s have no 1, and yet they are equal already. On `s = "0000"`, `target = "0000"`, asking only for a 1 in both returns `false`. The answer is `true`, with no moves at all.

Looking at one string only is wrong as well. `111` can't become `000`, and `0000` can't become `1000`.

A property that no move can change is called an invariant. Here it is whether the string has a 1. When a question lets you repeat a move for ever, look for what the move can't change.

### Cost

Comparing the strings and looking for a 1 in each read every character at most a few times, so this is O(n) time. Nothing is stored that grows with the input, so it is O(1) space.
