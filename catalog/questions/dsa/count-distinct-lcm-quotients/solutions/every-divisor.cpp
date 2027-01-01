class Solution {
public:
    int countDistinctLcmQuotients(long long a) {
        if (a == 0) return 1;
        int count = 0;
        for (long long d = 1; d <= a; d++) {
            long long remainder = a % d;
            if (remainder == 0) count++;
        }
        return count;
    }
};
