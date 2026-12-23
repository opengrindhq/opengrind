#include <algorithm>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> kSmallestPairs(vector<int>& nums1, vector<int>& nums2, int k) {
        priority_queue<tuple<long long, int, int>> best;  // {total, i, j}: the largest sum kept sits in front
        int rows = min((int)nums1.size(), k), columns = min((int)nums2.size(), k);
        for (int i = 0; i < rows; i++) {
            vector<long long> sums(columns);
            for (int j = 0; j < columns; j++) {
                sums[j] = (long long)nums1[i] + nums2[j];
            }
            for (int j = 0; j < columns; j++) {
                best.emplace(sums[j], i, j);
                if ((int)best.size() > k) {
                    best.pop();
                }
            }
        }
        vector<vector<int>> result;
        while (!best.empty()) {
            auto [total, i, j] = best.top();
            best.pop();
            result.push_back({nums1[i], nums2[j]});
        }
        return result;
    }
};
