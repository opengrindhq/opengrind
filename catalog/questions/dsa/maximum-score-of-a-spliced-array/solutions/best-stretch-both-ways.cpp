#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScoreAfterSplice(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        long long total1 = 0, total2 = 0;
        for (int i = 0; i < n; i++) {
            total1 += nums1[i];
            total2 += nums2[i];
        }
        long long gain1 = 0, gain2 = 0;  // the most either sum can gain; 0 is swapping nothing
        long long run1 = 0, run2 = 0;    // what the open stretch adds to each sum, never below 0
        for (int i = 0; i < n; i++) {
            int diff1 = nums2[i] - nums1[i], diff2 = nums1[i] - nums2[i];  // what swapping this position adds to each sum
            long long change1 = run1 + diff1;
            long long change2 = run2 + diff2;
            run1 = max(0LL, change1);  // below zero: drop the stretch and start fresh
            run2 = max(0LL, change2);
            gain1 = max(gain1, run1);
            gain2 = max(gain2, run2);
        }
        long long score1 = total1 + gain1;
        long long score2 = total2 + gain2;
        return (int)max(score1, score2);
    }
};
