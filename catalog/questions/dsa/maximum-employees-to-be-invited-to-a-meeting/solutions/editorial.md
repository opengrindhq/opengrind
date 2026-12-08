## Peel off the members nobody likes, then read the rings

Every member has exactly one favorite, so the favorites form a graph where each member has one arrow out. Following arrows from any member always ends on a ring. Some members hang off these rings as lines of fans, each one liking the member in front of it.

Start with the members nobody likes. Each of them can sit at the end of a line of fans. Remove one such member, and pass the length of the longest line so far on to the favorite it points at. That favorite's own line gets one longer. Keep removing members whose count of fans has dropped to zero. Whatever is left is on a ring.

Now read the rings. A ring of three or more members can be seated only as a whole, so it counts for its full length. A pair of members who like each other is different: each of them can also take a line of fans on its free side. So a pair counts for 2 plus the longest line behind each member. Each pair with its lines is a straight chain, and chains from different pairs can be joined end to end around one table, so all pairs add up. The answer is the larger of the best ring and the sum over all pairs.

Take the second example, `favorite = [1, 0, 1, 0, 3]`. Members 2 and 4 nobody likes, so they are removed first. Member 2 gives a line of 1 to member 1. Member 4 gives a line of 1 to member 3, and member 3 is then free, so it passes a line of 2 to member 0. What remains is the pair 0 and 1. Their lines are 2 and 1, so the pair counts for 2 + 2 + 1 = 5.

Time is O(n) and space is O(n): each member is removed once, and each member on a ring is visited once.
