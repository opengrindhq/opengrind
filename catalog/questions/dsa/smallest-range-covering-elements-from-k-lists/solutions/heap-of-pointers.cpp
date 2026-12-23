#include <algorithm>
#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestRange(vector<vector<int>>& nums) {
        // Each entry is (value, list index, position); the smallest value is on top.
        using Entry = tuple<int, int, int>;
        priority_queue<Entry, vector<Entry>, greater<Entry>> heap;
        int high = nums[0][0];
        for (int i = 0; i < (int)nums.size(); i++) {
            heap.push({nums[i][0], i, 0});
            high = max(high, nums[i][0]);
        }
        // {width, low, high} of the narrowest range so far.
        vector<int> best;
        while (true) {
            auto [low, i, j] = heap.top();
            int width = high - low;
            if (best.empty() || width < best[0] || (width == best[0] && low < best[1])) {
                best = {width, low, high};
            }
            if (j + 1 == (int)nums[i].size()) break;
            int nxt = nums[i][j + 1];
            high = max(high, nxt);
            heap.pop();
            heap.push({nxt, i, j + 1});
        }
        return {best[1], best[2]};
    }
};
