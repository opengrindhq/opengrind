#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static long long pairs(long long k) { return k * (k - 1) / 2; }

public:
    int subsequencesWithMiddleMode(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<int> values = nums;
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int d = values.size();
        vector<int> a(n);
        for (int i = 0; i < n; i++) a[i] = lower_bound(values.begin(), values.end(), nums[i]) - values.begin();
        vector<long long> total(d, 0);
        for (int v : a) total[v]++;
        vector<long long> left(d, 0);  // how many of each value stand before position j
        long long equalLeft = 0;  // pairs of equal numbers on the left side
        long long equalRight = 0;  // and on the right side
        for (long long c : total) equalRight += pairs(c);
        long long answer = 0;
        // Fix the middle pick at position j. Two picks come from its left and two from its right.
        for (int j = 0; j < n; j++) {
            int middle = a[j];
            long long after = n - 1 - j;
            long long sameLeft = left[middle];
            long long sameRight = total[middle] - sameLeft - 1;
            long long otherLeft = j - sameLeft;
            long long otherRight = after - sameRight;
            equalRight -= sameRight;  // position j has left the right side

            // Three or more copies of the middle value: the other picks can be anything.
            long long three = pairs(sameLeft) * pairs(otherRight) + pairs(otherLeft) * pairs(sameRight)
                + sameLeft * otherLeft * sameRight * otherRight;
            long long four = pairs(sameLeft) * sameRight * otherRight + sameLeft * otherLeft * pairs(sameRight);
            long long moreCopies = three + four + pairs(sameLeft) * pairs(sameRight);

            // Exactly two copies: one value v from one side, and two different values, neither of them v, from the other.
            long long twoCopies = 0;
            if (j >= 2 && after >= 2 && sameLeft + sameRight > 0) {
                // Pairs of equal numbers on each side, without the middle value.
                long long otherEqualLeft = equalLeft - pairs(sameLeft);
                long long otherEqualRight = equalRight - pairs(sameRight);
                long long differentLeft = 0;
                long long differentRight = 0;
                for (int v = 0; v < d; v++) {
                    if (v == middle) continue;
                    long long onLeft = left[v];
                    long long onRight = total[v] - onLeft;
                    // All pairs without v, less the equal ones.
                    differentRight += onLeft * (pairs(otherRight - onRight) - (otherEqualRight - pairs(onRight)));
                    differentLeft += onRight * (pairs(otherLeft - onLeft) - (otherEqualLeft - pairs(onLeft)));
                }
                twoCopies = sameLeft * differentRight + sameRight * differentLeft;
            }

            long long count = moreCopies + twoCopies;
            answer += count;
            equalLeft += sameLeft;  // position j joins the left side
            left[middle]++;
        }
        return (int)(answer % MOD);
    }
};
