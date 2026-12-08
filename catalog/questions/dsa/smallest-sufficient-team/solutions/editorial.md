## Try every group, smallest first

Try teams of one person, then two, then three, and so on. For each size, check every group of people of that size, and stop at the first group whose skills cover every requirement. Because sizes are tried in order, the first team found is a smallest one.

This is correct, but the number of groups grows very fast: with 60 people, a team of eight already has about 2.6 billion groups to check. It is O(2^p * p) time, where p is the number of people.

## Keep the smallest team for each set of skills

With at most 16 required skills, a set of skills fits in a number: give each skill one bit. Build up the answer one person at a time. For every set of skills reached so far, keep the smallest team that covers exactly that set.

When a person joins, every set you have already reached can grow by that person's skills. Two teams that cover the same set are interchangeable from then on, so only the smaller one needs to be kept.

Walk through `req_skills = ["red", "blue", "green"]` and people `[["red"], ["blue", "green"], ["red", "blue"]]`. Each number below is the set of covered skills, written as the skills it contains:

| After person | Sets reached (smallest team) |
|---|---|
| start | {} : [] |
| 0 (red) | {red} : [0] |
| 1 (blue, green) | {red} : [0], {blue, green} : [1], {red, blue, green} : [0, 1] |
| 2 (red, blue) | {red, blue} : [2] is new. {red, blue, green} stays at [0, 1]: [1, 2] ties it and is not smaller, and no single person covers all three |

The answer is the team stored for the full set: `[0, 1]`.

There are 2^s sets and each person is tried against each set once, so this is O(2^s * p * s) time and O(2^s * s) space, where s is the number of required skills. The extra factor s is copying a team, which never holds more than s people.
