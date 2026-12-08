## Pattern

A per-row rule. Each row gets one value, chosen by a CASE expression built on two plain tests.

## Key insight

Each baker is judged alone, by two tests. The baker number leaves a remainder of 1 when divided by 2. The first letter of the name is not a capital M. Test that first letter by itself, because a comparison of one character is case-sensitive, so a small m is not a capital M. If either test fails, the bonus is 0.

## Questions that lead there

1. Take Maya in the example. Which fact about her decides her bonus, and why does she get 0?
2. Tomas gets 0 and Rosa gets her wage, and neither name starts with M. What decides it?
3. Picture a baker called mateo with number 1. What does the rule say? Does a small m count as a capital M?
4. AnaMaria has a capital M, but not at the start. Which part of the name does the rule ask about?
5. How would you check only the first letter? What would you compare it with, and does that comparison ignore case?
6. A baker who fails either test should get a particular value. What value is it, and what does your query give if you leave that branch out?

## Traps

- **A case-blind pattern test for the start of the name.** Candidates often reach for a "starts with M" pattern. Ask: "Does that test tell M from m?" Let them run `lowercase-m-name`.
- **Looking for an M anywhere in the name.** Ask: "Where does the rule say the capital M must be?" Let them run `m-later-in-name`.
- **Forgetting the number test.** Ask: "What does the rule say about an even baker number?" Let them run `even-numbers`.
- **Leaving out the zero branch.** Ask: "What does a baker who fails the rule get?" Without a default value the failing rows come back as NULL. Let them run `capital-m-odd-numbers`.

## Prerequisites

- Writing a CASE expression with WHEN, THEN, ELSE and END inside a SELECT.
- Using the remainder operator to tell odd numbers from even ones.
- Knowing that comparing two texts with equals keeps capitals and small letters apart.
