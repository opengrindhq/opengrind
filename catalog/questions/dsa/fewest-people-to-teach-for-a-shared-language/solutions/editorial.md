## Tally the needy users for each language

One lesson can fix several friendships at once. So fixing the friendships one at a time doesn't tell you the fewest lessons.

The plain way is to try each language with every possible group of users to teach. But `m` users make 2^m groups, and `m` can be 500. We need to know at once who must be in the group.

### Look at one failing friendship

Take two friends who share no language. We teach only one language, so nobody gains any other. If these two end up sharing a language, it must be the one we taught. So both of them have to know it.

The picture below shows users 1 and 4 of the fourth example. Teach language 3 and both must learn it. Teach language 1 and only user 1 must, because user 4 knows it already.

<figure data-figure="one-pair"></figure>

That leaves no choice. Once the language is picked, each user in a failing friendship either knows it or has to learn it.

### Collect the needy users

Call a user needy if they are in at least one failing friendship. We go through the friendships once and put both friends of each failing one in a set. A set holds each user once, however many times we add them.

In the picture below, watch user 4. All three failing friendships include that user, who is added only the first time.

<figure data-figure="find-needy"></figure>

Users 3 and 5 never turn blue. They can already talk to all their friends, so they never need a lesson.

### Price each language

The cost of a language is the number of needy users who don't know it. We work that out for each language and keep the smallest. The search starts from `m`, because teaching everyone always works.

In the picture below, the needy users are blue. Each step goes down one column. The orange cells are the needy users with no dot there.

<figure data-figure="price-languages"></figure>

Language 1 is the one most users know, yet it costs 3. Two of the users who know it, 3 and 5, needed nothing. Language 3 costs only 2.

### Why it's correct

Every needy user must know the chosen language, so no plan can teach fewer than the count. The count is also enough. After those lessons, both friends in each failing pair know the language. The other pairs could talk before, and nobody forgets anything.

The trap is adding up lessons for each friendship. User 4 lacks language 3 and is in three failing friendships, so that sum charges for user 4 three times. The picture below runs this mistake.

<figure data-figure="counted-twice"></figure>

It returns 3 where the answer is 2. The total for language 3 comes out too high, so another language wins.

### Cost

Let `f` be the number of friendships. Comparing two friends looks at up to `n` languages, so all the friendships take O(f · n). Pricing `n` languages over at most `m` needy users takes O(n · m). The time is O(n · m + f · n). Storing who knows what takes O(n · m) space.
