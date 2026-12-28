## Pattern

Finding the n-th number of a list by working out its digits, last digit first, without building the list.

## Key insight

With 0 in front, every row of ten that is left keeps exactly nine numbers, ending in 0 to 8. So the remainder after dividing the position by 9 is the last digit. The rows come in nines as well, so the count of full rows gives the next digit in the same way.

## Questions that lead there

1. Show `question`. Which number sits at position 9? Which one sits at position 10?
2. You could count up and skip the numbers with a 9. How many numbers do you check to reach position 100,000?
3. Write the numbers in rows of ten. How many numbers does each row lose? Is there a row that loses more?
4. Show `nine-to-a-row` up to the numbers. How many numbers can a row keep?
5. Put 0 in front, at position 0. At which position does each row start? Now show the positions.
6. To reach position 86, how many full rows do you pass, and how many numbers are left over? What does that say about the last digit?
7. You passed nine rows. Is the next row the nineties? Which digit goes in the tens place?
8. Show `digit-by-digit`, then step through it. Before each step, ask what is left over.
9. Which digits can be left over when you divide by 9? What way of writing numbers uses only those digits?
10. What does the loop do with position 1?

## Traps

- **Checking only the last digit while counting up.** Ask what comes after 88. Let them run `eighty-first`: it gives 90, and the answer is 100.
- **Reading the digits back with places worth 1, 9 and 81.** Ask what number those places rebuild. Let them run `example-1`: it gives 9 again, and the answer is 10.
- **Putting the digits in the order found.** Ask which place the first digit found belongs to. Let them run `example-1`: the digits come out as 0, then 1, which reads as 1 and not 10.
- **Taking 1 from the position first.** Ask which number has position 0 once 0 is in front. Let them run `example-3`: it gives 0, and the answer is 1.

## Prerequisites

- Division with a remainder.
- Place value: what each digit of a number is worth.
