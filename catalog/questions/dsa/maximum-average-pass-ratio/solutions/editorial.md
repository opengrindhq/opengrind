## Scan every class for each student

Hand out the extra students one at a time. For each student, check every class: how much would its ratio rise if one more student passed? Give the student to the class with the biggest rise. Then add up the final ratios and divide by the number of classes.

Choosing the best class by the rise, not the ratio, is what makes this correct. But each student costs a full scan of all the classes. With 100,000 classes and 100,000 students, that is about 10 billion checks, so it is far too slow for the limits. Time is O(extra_students × n) and space is O(n).

## Keep the classes in a heap by gain

Only the class that receives a student changes. So the classes can sit in a max-heap, keyed on the rise each would get from one more student. Take the top class, give it a student, work out its new rise, and push it back. Each student costs one heap update, which is O(log n).

Work through `[[1, 2], [9, 10]]` with one student. The first class has a rise of 2/3 − 1/2 ≈ 0.167. The second has a rise of 10/11 − 9/10 ≈ 0.009. The heap gives the student to the first class. The final ratios are 2/3 and 9/10, so the average is (0.667 + 0.9) / 2 ≈ 0.783.

When the students are used up, add up the ratios of all the classes in the heap and divide by the number of classes. Time is O((n + extra_students) log n) and space is O(n).
