class Solution {
public:
    int countDistinctLcmQuotients(long long a) {
        if (a == 0) return 1;
        int count = 0;
        for (long long d = 1; d * d <= a; d++) {
            if (a % d == 0) count += (d * d == a) ? 1 : 2;
        }
        return count;
    }
};
