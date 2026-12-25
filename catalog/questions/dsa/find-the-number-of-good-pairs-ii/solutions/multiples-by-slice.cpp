#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfPairs(vector<int>& nums1, vector<int>& nums2, int k) {
        int top = *max_element(nums1.begin(), nums1.end());
        vector<long long> count(top + 1, 0);
        for (int v : nums1) count[v]++;
        // -1 marks a target whose answer has not been computed yet.
        vector<long long> answerFor(top + 1, -1);
        long long total = 0;
        for (int y : nums2) {
            long long t = (long long)y * k;
            if (t > top) continue;
            if (answerFor[t] < 0) {
                long long sum = 0;
                for (long long m = t; m <= top; m += t) sum += count[m];
                answerFor[t] = sum;
            }
            long long pairs = answerFor[t];
            total += pairs;
        }
        return total;
    }
};
