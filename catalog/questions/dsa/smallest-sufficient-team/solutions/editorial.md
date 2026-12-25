## Try every group, smallest first

A person's skills overlap with other people's. So we can't tell how useful someone is until we know who else is on the team.

The simplest way is to check every group of people. Start with single people, then pairs, then groups of three. Stop at the first group that misses no skill.

The picture below does this on the fourth example. Watch the lower grid: each crossed group still misses a skill.

<figure data-figure="every-group"></figure>

The first team found is a smallest one, because every smaller group has already failed. But the number of groups explodes. From 60 people you can pick 8 in about 2.6 billion ways.

With `p` people and `s` skills, the search takes O(2^p · p · s) time in the worst case. The largest team needs `s` people, and each level of the search holds the skills known so far. That is O(s²) space.

## Keep the smallest team for each set of skills

A quick idea is to always take the person with the most new skills. The picture below runs it on a case with six skills.

<figure data-figure="most-new"></figure>

It returns three people where two are enough. The best first pick depends on who comes after, so no single pick is safe.

We need to keep more than one team as we go. But we don't need to keep them all. Suppose two teams know exactly the same skills. Anyone who joins later adds the same skills to either one. So the bigger team can never win, and we can drop it.

That leaves one team for each set of skills. With 16 skills there are only 2^16 = 65,536 sets, however many groups of people there are.

The picture below adds the three people one at a time. Each column is a set of skills. Watch the last row: that is where a team loses to one that knows the same skills.

<figure data-figure="skill-sets"></figure>

### One number for each set

Give each skill one bit of a number: 1 for the first, 2 for the second, 4 for the third. A set of skills is then a single number, and the columns above are numbers 0 to 7. The bitwise OR of two sets, `mask | have`, is everything known by either.

So the teams fit in a list indexed by that number. Such a number is called a bitmask, and keeping the best answer for each one is bitmask dynamic programming.

### A kept team can still be replaced

A team in the list is the smallest one found so far. A later person may do better. In the picture below, the last person knows both skills alone.

<figure data-figure="one-replaces-two"></figure>

So the answer is read only after everyone has been added. Stopping as soon as every skill is known returns two people on this test, `keep-every-new-trap`. One is enough.

### Why nothing is missed

Take any smallest team and add its members in the order of the list. After each one, the kept team for the skills known so far is no bigger than this part of it. At the end, the kept team for the full set is no bigger than the whole team. So it is a smallest team too.

A team made in this pass may be met again in the same pass. Adding the same person again reaches no new skill, and the team would only get bigger. So the code keeps the old one.

### Cost

There are `2^s` sets, and each of the `p` people is tried on each set once. That is about 4 million steps for 16 skills and 60 people. Making a new team copies at most `s` people, so the time is O(2^s · p · s). The list holds `2^s` teams of at most `s` people, which is O(2^s · s) space.
