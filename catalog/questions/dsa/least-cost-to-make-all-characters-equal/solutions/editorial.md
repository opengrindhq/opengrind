## Try every character to keep

One flip changes many characters at once, so fixing one spot seems to disturb all the others. What does a single flip really change?

Take two neighbours inside the flipped stretch. Both turn over, so equal ones stay equal and different ones stay different. The same is true outside it. Only the two neighbours on either side of the stretch's inner end are affected.

<figure data-figure="one-flip"></figure>

So look only at the places where neighbours differ. Each needs a flip that stops exactly there. It can come from the left end or from the right end.

Flips from the two ends never need to overlap. Where they do, the shared part is flipped twice, which leaves it as it was. Trim that part from both, and the result is the same for less. If the two exactly cover the string, drop both: turning every character over makes none of them match better.

So some character can always stay as it is. Places before it are fixed from the left end, and places after it from the right end. We don't know which character, so try them all.

The picture below does this for `100101`. Each row is the bill for one kept character.

<figure data-figure="every-keeper"></figure>

The least bill is 7. Each of the `n` rows looks at `n - 1` places, so this is O(n²) time. The list of prices takes O(n) space. For 100,000 characters that is about 10 billion prices, which is too slow.

## Pay the cheaper flip at each gap

Read that grid down a column instead. Where neighbours differ, it holds only two prices, one for each end. For neighbours `i` and `i + 1`, a flip from the left end costs `i + 1`. One from the right end costs `n - i - 1`.

A flip that stops at one place changes nothing at any other. So no place cares what we chose elsewhere, and each can simply take its smaller price.

Watch the crossed-out prices in the picture below. The equal neighbours pay neither price, and every other place pays one.

<figure data-figure="smaller-price"></figure>

Brute force filled six rows to find 7. Here one pass adds up 1, 3, 2 and 1.

### Why no plan is cheaper

Every place where neighbours differ needs a flip that stops there, and one flip stops at only one place. So any plan pays at least the smaller price at each of them. Our plan pays exactly that.

The flips also finish the job: afterwards no two neighbours differ, so all the characters are equal. We never need to choose between all `0` and all `1`. Taking the best choice at each step like this is called a greedy algorithm.

The trap is to flip only from the left end. On `1110` that costs 3, but flipping the last character alone costs 1.

### Cost

There are `n - 1` places and each takes constant work, so this is O(n) time. Only the total is stored, so it is O(1) space.

Keep the total in a 64-bit integer. For 100,000 alternating characters it reaches 2,500,000,000, which is more than a 32-bit integer holds.
