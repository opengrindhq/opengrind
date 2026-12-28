class Solution {
public:
    long long distributeCandies(int n, int limit) {
        long long over = limit + 1LL;  // the fewest candies that break the limit
        long long count = 0;
        // Put 0, 1, 2, then 3 children over the limit. `times` holds the sign and how many groups of children there are.
        const long long times[] = {1, -3, 3, -1};
        for (int children = 0; children <= 3; children++) {
            long long left = n - children * over;
            // Ways to share `left` candies among three children with no limit.
            long long ways = left >= 0 ? (left + 2) * (left + 1) / 2 : 0;
            count += times[children] * ways;
        }
        return count;
    }
};
