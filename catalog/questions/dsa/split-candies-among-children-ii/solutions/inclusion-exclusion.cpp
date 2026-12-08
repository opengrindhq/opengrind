class Solution {
public:
    long long distributeCandies(int n, int limit) {
        long long over = (long long)limit + 1;
        long long total = n;
        return ways(total) - 3 * ways(total - over) + 3 * ways(total - 2 * over) - ways(total - 3 * over);
    }

private:
    // Ways to give `total` candies to three children with no cap.
    long long ways(long long total) {
        return total >= 0 ? (total + 2) * (total + 1) / 2 : 0;
    }
};
