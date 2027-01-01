#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> solveQueries(vector<int>& nums, vector<int>& queries) {
        int n = nums.size();
        unordered_map<int, vector<int>> positions;
        for (int index = 0; index < n; index++) positions[nums[index]].push_back(index);
        vector<int> best(n, -1);
        for (auto& entry : positions) {
            vector<int>& group = entry.second;
            int m = group.size();
            if (m < 2) continue;
            for (int t = 0; t < m; t++) {
                int i = group[t];
                int after = group[(t + 1) % m];
                int before = group[(t - 1 + m) % m];
                int forward = (after - i + n) % n;
                int backward = (i - before + n) % n;
                best[i] = min(forward, backward);
            }
        }
        vector<int> answers;
        for (int q : queries) answers.push_back(best[q]);
        return answers;
    }
};
