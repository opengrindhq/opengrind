## Build words one group at a time

For two groups, two nested loops would list every word. But the string can hold any number of groups, so we can't know how many loops to write.

Read the string one place at a time instead, and keep a list of all the words so far. Begin with one empty word.

- **A plain letter** goes on the end of every word. The number of words stays the same.
- **A group in braces** splits every word. Each word is copied once for each option, with that option on its end. So 2 words and a group of 2 options make 4 words.

This works because the places don't affect each other. A group offers the same options whatever letters came before it, so every word so far must take every option.

The picture below runs this on `"{d,b}o{t,g}s"`. Watch each column fill from the one before it. Only the groups make a word split in two.

<figure data-figure="grow"></figure>

The full set of choices, one from each group, is called a cartesian product.

### Why nothing is missed or repeated

Take any word the string can stand for. Its first letter names one line from the empty word, its second letter names the next, and so on. So exactly one path ends at that word. The code builds every path once, so it finds the word once.

### The traps

**The order.** The words come out in the order the braces list the options. For `"{b,a}"` that is `b`, then `a`, but the answer is `a`, `b`. So sort the list at the end. The test `unsorted-options` catches a missing sort.

Sorting the options inside each group before using them works too. Every word has the same length, so the list then stays in order as it grows.

**The last letters.** Letters after the last closing brace still belong to every word. Code that only acts when it meets a group can drop them. The test `trailing-letter` catches this.

### Cost

Call the number of words `R` and the length of each word `L`. `R` is the product of the group sizes.

There are `L` places, and each one writes out at most `R` words of at most `L` letters. That is O(R × L²) time. The sort compares words about R × log R times, and one comparison reads up to `L` letters. So the total is O(R × L² + R × L × log R).

The lists hold at most `R` words of `L` letters each, so the space is O(R × L). The answer alone needs that much.
