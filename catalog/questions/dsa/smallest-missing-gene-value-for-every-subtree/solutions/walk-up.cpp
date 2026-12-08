#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestMissingValueSubtree(vector<int>& parents, vector<int>& nums) {
        int n = parents.size();
        vector<int> answers(n, 1);
        int start = -1;
        for (int person = 0; person < n; person++) {
            if (nums[person] == 1) start = person;
        }
        if (start == -1) return answers;

        vector<vector<int>> children(n);
        for (int person = 1; person < n; person++) children[parents[person]].push_back(person);

        // Gene values are distinct and at most n + 1 can matter, so a flag per value is enough.
        vector<bool> collected(n + 2, false);
        int missing = 1;
        int node = start, cameFrom = -1;
        while (node != -1) {
            if (nums[node] <= n + 1) collected[nums[node]] = true;
            for (int other : children[node]) {
                if (other == cameFrom) continue;
                vector<int> stack = {other};
                while (!stack.empty()) {
                    int person = stack.back();
                    stack.pop_back();
                    if (nums[person] <= n + 1) collected[nums[person]] = true;
                    for (int below : children[person]) stack.push_back(below);
                }
            }
            while (collected[missing]) missing++;
            answers[node] = missing;
            cameFrom = node;
            node = parents[node];
        }
        return answers;
    }
};
