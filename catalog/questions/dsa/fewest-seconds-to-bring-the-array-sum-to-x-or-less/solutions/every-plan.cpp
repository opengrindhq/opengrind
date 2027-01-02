#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(vector<int>& nums1, vector<int>& nums2, int x) {
        int n = nums1.size();
        if (accumulate(nums1.begin(), nums1.end(), 0LL) <= x) return 0;
        vector<vector<int>> plans = {nums1};  // the values each plan so far leaves
        for (int second = 1; second <= n; second++) {
            vector<vector<int>> longer;
            for (const auto& values : plans) {
                vector<int> grown = values;
                for (int i = 0; i < n; i++) grown[i] += nums2[i];
                for (int pick = 0; pick < n; pick++) {
                    vector<int> left = grown;
                    left[pick] = 0;
                    long long total = accumulate(left.begin(), left.end(), 0LL);
                    if (total <= x) return second;
                    longer.push_back(left);
                }
            }
            plans = move(longer);
        }
        return -1;
    }
};
