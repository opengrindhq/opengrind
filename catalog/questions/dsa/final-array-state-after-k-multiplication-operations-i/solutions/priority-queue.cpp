#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getFinalState(vector<int>& nums, int k, int multiplier) {
        using P = pair<long long, int>;
        priority_queue<P, vector<P>, greater<P>> heap;  // pairs compare by number, then by index
        for (int i = 0; i < (int)nums.size(); i++) {
            heap.push({nums[i], i});
        }
        for (int op = 0; op < k; op++) {
            auto [val, idx] = heap.top();
            heap.pop();
            long long grown = val * multiplier;
            heap.push({grown, idx});
        }
        vector<int> res(nums.size());
        while (!heap.empty()) {
            auto [val, idx] = heap.top();
            heap.pop();
            res[idx] = val;
        }
        return res;
    }
};
