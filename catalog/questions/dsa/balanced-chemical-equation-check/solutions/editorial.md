## Check one element at a time

The atoms of one element are spread over the whole line. In the third example, the right side has `O` in two molecules, and one of them has a 2 in front. We can't compare until they are added up.

So first write down what each name is worth. A name's atoms are the number in front of its molecule times the number after the name. In `2O2`, `O` is worth 2 × 2 = 4. Each name becomes one entry: an element and its atoms.

By hand, you would then check one element at a time. Add up its entries on the left, then on the right. If the two totals differ, stop and return `false`.

The picture below does this on the third example. Watch how many entries each step reads, and how few it uses.

<figure data-figure="each-element"></figure>

This is correct, because the equation balances exactly when every element does. But each element means reading every entry again. With `n` characters and `k` different elements, that is O(n × k) time. The entries take O(n) space.

Element names can be any length here. An equation of 100,000 characters can hold more than 16,000 different names on each side. That is over 500 million reads.

## Count atoms on each side

When we read an entry for `O`, we already know which total it belongs to. So add it there at once, and there is no need to come back for it.

Keep one total for each element, in a hash map: a store that finds a value by its key. Here the key is the element's name. The left side has one map and the right side has another.

The picture below reads each side once. Watch the number in front stay with its whole molecule, and the last step add to a total that is already there.

<figure data-figure="one-pass"></figure>

### Where a name ends

`Co` is cobalt, one element. `CO` is carbon and oxygen, two elements. Only the size of the second letter tells them apart.

So take the capital letter, then keep going while the letters are lowercase. Read the digits after that the same way, until they stop. The picture below shows the rule on the fourth example.

<figure data-figure="name-ends"></figure>

Code that skips the lowercase letters reads `Co` as `C`. It then returns `true` on this example.

### Why it's correct

Every character belongs to one number or one name, so no atom is missed or added twice. At the end, each map holds the full total of every element on its side.

The maps must match in both directions. In the test `largest-count-extra-atom`, `H` appears only on the right. Code that checks only the left side's elements never sees it.

### The coefficient belongs to the whole molecule

A common mistake is to use the number in front once, on the first element. The picture below runs that code on the test `coefficient-trap`. Watch the total of `O` on the left.

<figure data-figure="first-only"></figure>

### Cost

Each character is read a fixed number of times, and each name is one update of a map. So the time is O(n). The split molecules and the maps hold at most the characters of the line, so the space is O(n).

One total can pass a trillion, since a single name can be worth 10,000 × 10,000 = 100 million atoms. In C++ and Java, use 64-bit totals.
