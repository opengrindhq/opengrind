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
        for (int left = 0; left < n; left++) {
            long long change1 = 0, change2 = 0;
            for (int right = left; right < n; right++) {
                int diff1 = nums2[right] - nums1[right];  // what swapping this position adds to nums1's sum
                change1 += diff1;
                change2 -= diff1;
                gain1 = max(gain1, change1);
                gain2 = max(gain2, change2);
            }
        }
        long long score1 = total1 + gain1;
        long long score2 = total2 + gain2;
        return (int)max(score1, score2);
    }
};
