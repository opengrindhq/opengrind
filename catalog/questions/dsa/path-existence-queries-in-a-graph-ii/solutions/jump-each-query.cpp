#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathLengths(vector<int>& nums, int maxDiff, vector<vector<int>>& queries) {
        int n = nums.size();
        // far[i] is the last node one edge can reach from i. Values are sorted, so that is a run.
        vector<int> far(n);
        int j = 0;
        for (int i = 0; i < n; i++) {
            j = max(j, i);
            int limit = nums[i] + maxDiff;
            while (j + 1 < n && nums[j + 1] <= limit) j++;
            far[i] = j;
        }
        vector<int> answers;
        for (auto& q : queries) {
            int u = q[0], v = q[1];
            if (u > v) swap(u, v);
            int cur = u, steps = 0;
            while (cur < v) {
                steps++;
                int landing = far[cur];
                if (landing == cur) {
                    // No edge goes past this node, so v is out of reach.
                    steps = -1;
                    break;
                }
                cur = landing;
            }
            answers.push_back(steps);
        }
        return answers;
    }
};
