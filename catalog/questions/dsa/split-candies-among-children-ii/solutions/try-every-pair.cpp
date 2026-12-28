class Solution {
public:
    long long distributeCandies(int n, int limit) {
        long long count = 0;
        for (int first = 0; first <= n; first++) {
            int rest = n - first;  // candies for the other two children
            for (int second = 0; second <= rest; second++) {
                int third = rest - second;
                if (first <= limit && second <= limit && third <= limit) {
                    count++;
                }
            }
        }
        return count;
    }
};
