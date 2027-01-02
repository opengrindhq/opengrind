## Build the numbers in order

Lucky numbers thin out fast. There are only six below 100, so testing every ordinary number wastes nearly all the work.

We can build just the lucky ones. Put a 4 or a 7 after a lucky number, and you get a longer lucky number. Begin with an empty start that has no digits, and it makes 4 and 7. Those make 44, 47, 74 and 77, and so on.

Number the entries by place, and let the empty start be place 1. Then the `k`-th lucky number is at place `k + 1`. The picture below walks the third example, `k = 10`. Watch which two places each entry fills.

<figure data-figure="grow"></figure>

The list stays in order without a sort. A smaller entry goes first, so its pair comes out before any larger entry's pair. Within a pair, the 4 comes before the 7. And no lucky number is missed: take the last digit off any of them and you get an earlier entry.

Every step adds two entries, so reaching place `k + 1` takes about `k / 2` steps. A number has about log k digits to copy, so this is O(k log k) time. The list takes O(k log k) space. For a `k` of a billion, that is far too much to build for one answer.

## Climb from the k-th place

Look at the places in that picture. Place 2 filled places 4 and 5. Place 5 filled places 10 and 11. Each entry adds two, so the entry at place `p` always fills `2p` and `2p + 1`.

That means a place tells us two things without any list:

- **Its last digit.** An even place was made by adding a 4, an odd one by adding a 7.
- **Where it came from.** Halve the place, rounding down, and you have the entry that made it.

So start at place `k + 1`. Read the last digit, halve, and repeat until you reach place 1, the empty start. The picture below does this for `k = 10`. Watch the boxes under the tree: they fill from the right.

<figure data-figure="climb"></figure>

The code collects the digits in the order it finds them, last one first, so it reverses them at the end.

### Why it is correct

Each climb undoes exactly one added digit. The place above is the only one that could have made this one, so the digits on the path are the number's own digits. The climb always ends, because halving any place above 1 gives a smaller one that is at least 1.

Halving a number and noting odd or even is how you write it in binary. So the answer is `k + 1` in binary, without its leading 1, with each 0 changed to 4 and each 1 to 7. For `k = 10`, 11 is `1011` in binary, which leaves `011`, or 477.

### The trap

Another way is to subtract how many numbers each length has: 2, then 4, then 8. The last number of a length breaks it easily. For `k = 2`, the answer is 7, the last one-digit number. A loop that subtracts while `k` is at least the count moves on to two digits and returns 77. Counting places has no such edge. The other slip is forgetting the empty start: climbing from `k` instead of `k + 1` returns an empty string for `k = 1`.

### Cost

Each step halves the place, so there are about log k steps. Even for a billion that is 29. The time is O(log k), and the digits take O(log k) space.
