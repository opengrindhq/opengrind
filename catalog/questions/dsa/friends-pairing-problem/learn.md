## Pattern

Count by cases on the last item, then build each count from smaller ones.

## Key insight

The last friend is single, or is in a pair with one of the other n - 1. Taking them out, with their partner if they have one, leaves the same question for one or two fewer friends. So the count for n is the count for n - 1, plus n - 1 times the count for n - 2.

## Questions that lead there

1. Show `question`. How many ways are there for one friend? For two? What makes two ways different?
2. Could we list every way for 20 friends? What could we do instead of listing?
3. Pick one friend, the last. What are the two things that can happen to them?
4. Show `last-friend` with D single. Cover the last column. What question is left?
5. Now show the rows where D is with A. How many friends are left to split? How many partners could D have had, and why does each give the same number of rows?
6. So what is the sum for n friends? Why is no way missed or counted twice?
7. Show `calls`, then step through it. How many ways are there to split nobody? Which group is worked out twice?
8. How could we work out each group's count only once? Where would we start?
9. Show `two-counts`, then step through it. What do the two arrows stand for? Why can the crossed-out box go?
10. How large does the count get? When should we take the remainder?

## Traps

- **Forgetting the choice of partner.** Adding the last two counts alone gives 3 for three friends. Ask: "How many friends could the last one pair with?" Let them run `three-friends`.
- **Never taking the remainder.** The count is right up to 18 friends and wrong after that. Let them run `nineteen-friends`.
- **Giving one friend zero ways.** They can't pair up, but staying single is a way. Let them run `one-friend`.
- **Giving no friends zero ways.** Then two friends lose the way where they pair up. Let them run `example-2`.

## Prerequisites

- Counting by cases without missing or repeating any.
- A function that calls itself, and turning it into a loop.
- Taking a remainder while adding and multiplying.
