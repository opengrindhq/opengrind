## Rebuild the string after each round

A move needs the same letter at both ends. When the ends match, you still have to choose how many letters to delete, and a wrong choice can get you stuck.

Start with the simplest plan. If the ends match, delete every letter of that kind from the front and from the back. Write what is left as a new string. Repeat until the ends differ, or one letter or none is left.

One case needs care. If what is left is two or more of the same letter, such as `aaa`, one move can split it into a front piece and a back piece. Nothing is left, so the answer is 0.

The picture below runs this on `aabcbacbba`. Watch how much of each row was already in the row above.

<figure data-figure="new-copies"></figure>

The answer is right, but every round writes out the whole middle again. Take 99,999 letters that alternate, `abab...a`. Each round removes only two of them, so there are about 50,000 rounds. Together they copy about 2.5 billion letters. That is O(n²) time, and O(n) space for the copy.

## Strip the runs from both ends with two pointers

The letters in the middle never change, so there is no need to copy them. Keep two positions instead: `left` on the first letter still here and `right` on the last. Deleting letters only moves these two inward. This technique is called two pointers.

### How many letters to take

A stretch of equal letters is called a run. The two runs at the ends can have different lengths. The picture below takes only one letter from each end at a time, on `aaacbaa`. Watch the third `a`.

<figure data-figure="too-few"></figure>

So **take the whole run from each end, in one move**. The picture below does that on `aabcbacbba`, the string from the first picture.

<figure data-figure="rounds"></figure>

### Why it's correct

Say both ends are `a`. Nothing between the two runs can go until every `a` in both of them is gone. If one end runs out first, the ends differ and the string is stuck with extra letters. Taking both runs together avoids that, and it always leaves the middle, which is the best any plan can reach.

The last round is different when only one run is left. The picture below follows each pointer through the first example, `bcaaaacb`. Watch `left` in the middle.

<figure data-figure="last-letters"></figure>

Two conditions are easy to get wrong here:

- The outer loop needs `left < right`. A single letter can't be both the front and the back piece, so it stays. With `left <= right`, the string `a` gives 0 instead of 1.
- The inner loops need `left <= right`. With `left < right`, the pointers stop on the same letter, and `aa` gives 1 instead of 0.

### Cost

Each step of an inner loop moves one pointer past one letter, and no letter is passed twice. That is O(n) time, however many rounds there are. Only two positions and one letter are stored, so it is O(1) space.
