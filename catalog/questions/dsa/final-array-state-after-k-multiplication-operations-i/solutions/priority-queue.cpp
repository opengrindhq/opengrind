#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getFinalState(vector<int>& nums, int k, int multiplier) {
        using P = pair<long long, int>;
        priority_queue<P, vector<P>, greater<P>> pq;
        for (int i = 0; i < (int)nums.size(); i++) {
            pq.push({nums[i], i});
        }
        for (int step = 0; step < k; step++) {
            auto [val, idx] = pq.top();
            pq.pop();
            pq.push({val * multiplier, idx});
        }
        vector<int> res(nums.size());
        while (!pq.empty()) {
            auto [val, idx] = pq.top();
            pq.pop();
            res[idx] = val;
        }
        return res;
    }
};
