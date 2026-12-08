#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> topInWindows(vector<int>& nums, int size, int top) {
        priority_queue<pair<int, int>> heap;
        vector<vector<int>> result;
        for (int i = 0; i < (int)nums.size(); i++) {
            heap.push({nums[i], i});
            int start = i - size + 1;
            if (start < 0) continue;
            vector<pair<int, int>> picked;
            while ((int)picked.size() < top) {
                auto item = heap.top();
                heap.pop();
                if (item.second < start) continue;
                picked.push_back(item);
            }
            vector<int> window;
            for (auto& item : picked) {
                window.push_back(item.first);
                heap.push(item);
            }
            result.push_back(window);
        }
        return result;
    }
};
