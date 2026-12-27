#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> topInWindows(vector<int>& nums, int size, int top) {
        priority_queue<pair<int, int>> heap; // (value, position), the largest value comes out first
        vector<vector<int>> result;
        for (int i = 0; i < (int)nums.size(); i++) {
            heap.push({nums[i], i});
            int start = i - size + 1; // the window is start..i
            if (start < 0) continue;
            vector<int> picked; // positions of this window's largest values, largest first
            while ((int)picked.size() < top) {
                while (heap.top().second < start) heap.pop(); // left of the window, so never needed again
                picked.push_back(heap.top().second);
                heap.pop();
            }
            vector<int> largest;
            for (int pos : picked) {
                heap.push({nums[pos], pos}); // the next window may need it too
                largest.push_back(nums[pos]);
            }
            result.push_back(largest);
        }
        return result;
    }
};
