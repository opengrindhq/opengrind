## Simulate each litre

The main tank's own litres are easy to add up. The hard part is the refills. Each one lets the truck drive further, which can bring it to another mark and another refill.

The simplest way is to follow the rules one litre at a time. Burn a litre, add 10 km, and add one to the litres burned so far. At every fifth litre, check the reserve. If it holds a litre, move one into the main tank. Stop when the main tank is empty.

The picture below runs this on the first example. Compare the two marks: a refill comes at the first, but not at the second.

<figure data-figure="burn-litres"></figure>

**The first trap is never looking at the reserve.** The picture below shows this on 20 litres with a reserve of 1. Watch the reserve in the sentences.

<figure data-figure="empty-reserve"></figure>

**The second trap is checking the main tank too early.** With 5 litres and a reserve of 3, the fifth litre empties the main tank. It is also a mark, so a refill still comes. The answer is 60 km, not 50. So check for a refill first, and only then ask whether the tank is empty.

There is one step for each litre burned. The refills add at most a quarter more litres, so that is O(main_tank) time. It keeps only a few numbers, which is O(1) space.

## Set one litre aside, then divide

A mark burns 5 litres, but its refill gives one back. So while refills keep coming, each mark costs the main tank only 4 litres.

Set one litre aside at the start. The first mark burns that litre and 4 from the rest of the tank. Its refill then takes the place of the litre set aside. So the rest only goes down, by 4 at each mark.

The picture below shows this on the third example. Watch the first column: each orange litre after the first came from the mark above it.

<figure data-figure="one-aside"></figure>

The number of marks the main tank can reach, while refills keep coming, is one division, rounded down:

`marks = (main_tank - 1) // 4`

The reserve must pay for each refill, so the refills are the smaller of `marks` and `additional_tank`. Each adds one litre, so the truck burns `main_tank + refills` litres, at 10 km each.

### Why it is exact

The next mark needs 5 litres: the one aside and 4 from the rest. So the truck reaches a mark exactly when the rest still holds 4. If the reserve runs out first, no more refills come, and the truck burns what is left. The first example shows this. Its 9 litres could bring 2 refills, but the reserve pays for only 1, so the answer is 100 km.

### Two traps

**Forgetting the one set aside.** With 4 litres and a reserve of 7, `4 // 4` finds one refill. But the truck stops after 4 litres and never reaches a mark. The answer is 40 km, not 50.

**Dividing by 5.** That forgets the litre each refill gives back. With 13 litres and a reserve of 3, `13 // 5` finds only 2 refills, but there are 3.

### Cost

A few sums and one division, whatever the input: O(1) time and O(1) space. With at most 100 litres in the main tank, the first way is quick too. The gain here is a shorter answer, not a speed you would notice.
