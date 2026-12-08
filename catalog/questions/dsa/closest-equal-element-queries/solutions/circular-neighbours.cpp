#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> solveQueries(vector<int>& nums, vector<int>& queries) {
        int n = nums.size();
        unordered_map<int, vector<int>> positions;
        for (int i = 0; i < n; i++) positions[nums[i]].push_back(i);
        vector<int> best(n, -1);
        for (auto& entry : positions) {
            vector<int>& group = entry.second;
            int m = group.size();
            if (m < 2) continue;
            for (int t = 0; t < m; t++) {
                int i = group[t];
                int forward = ((group[(t + 1) % m] - i) % n + n) % n;
                int backward = ((i - group[(t - 1 + m) % m]) % n + n) % n;
                best[i] = min(forward, backward);
            }
        }
        vector<int> answers;
        for (int q : queries) answers.push_back(best[q]);
        return answers;
    }
};
