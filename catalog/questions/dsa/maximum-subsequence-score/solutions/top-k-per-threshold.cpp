#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& nums1, vector<int>& nums2, int k) {
        int n = nums1.size();
        long long best = 0;
        for (int i = 0; i < n; i++) {
            // Every position whose nums2 value is at least the limit may be chosen.
            long long limit = nums2[i];
            vector<int> allowed;
            for (int j = 0; j < n; j++) {
                if (nums2[j] >= limit) {
                    allowed.push_back(nums1[j]);
                }
            }
            sort(allowed.begin(), allowed.end(), greater<int>());
            long long total = 0;
            for (int j = 0; j < min(k, (int)allowed.size()); j++) {
                total += allowed[j];
            }
            long long score = total * limit;
            // It only counts when there were k positions to choose.
            if ((int)allowed.size() >= k) {
                best = max(best, score);
            }
        }
        return best;
    }
};
