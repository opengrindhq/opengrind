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
        int bestWidth = 0, bestLow = 0, bestHigh = 0;
        bool found = false;
        while (true) {
            auto [low, i, j] = heap.top();
            int width = high - low;
            if (!found || width < bestWidth || (width == bestWidth && low < bestLow)) {
                found = true;
                bestWidth = width;
                bestLow = low;
                bestHigh = high;
            }
            if (j + 1 == (int)nums[i].size()) break;
            high = max(high, nums[i][j + 1]);
            heap.pop();
            heap.push({nums[i][j + 1], i, j + 1});
        }
        return {bestLow, bestHigh};
    }
};
