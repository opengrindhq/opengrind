class Solution {
public:
    int countDistinctLcmQuotients(long long a) {
        if (a == 0) return 1;
        int count = 0;
        for (long long d = 1; d * d <= a; d++) {
            if (a % d == 0) {
                long long partner = a / d;
                count += partner == d ? 1 : 2;
            }
        }
        return count;
    }
};
