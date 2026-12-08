#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> kSmallestPairs(vector<int>& nums1, vector<int>& nums2, int k) {
        using Entry = tuple<long long, int, int>;
        priority_queue<Entry, vector<Entry>, greater<Entry>> heap;
        for (int i = 0; i < (int)nums1.size() && i < k; i++) {
            heap.emplace((long long)nums1[i] + nums2[0], i, 0);
        }
        vector<vector<int>> result;
        while (!heap.empty() && (int)result.size() < k) {
            Entry top = heap.top();
            heap.pop();
            int i = get<1>(top), j = get<2>(top);
            result.push_back({nums1[i], nums2[j]});
            if (j + 1 < (int)nums2.size()) {
                heap.emplace((long long)nums1[i] + nums2[j + 1], i, j + 1);
            }
        }
        return result;
    }
};
