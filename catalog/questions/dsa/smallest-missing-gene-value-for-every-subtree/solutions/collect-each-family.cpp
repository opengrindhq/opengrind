#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestMissingValueSubtree(vector<int>& parents, vector<int>& nums) {
        int n = parents.size();
        vector<vector<int>> children(n);
        for (int child = 1; child < n; child++) children[parents[child]].push_back(child);

        vector<int> answers(n, 1);
        for (int person = 0; person < n; person++) {
            unordered_set<int> collected;
            vector<int> stack = {person};
            while (!stack.empty()) {
                int member = stack.back();
                stack.pop_back();
                collected.insert(nums[member]);
                for (int below : children[member]) stack.push_back(below);
            }
            int missing = 1;
            while (collected.count(missing)) missing++;
            answers[person] = missing;
        }
        return answers;
    }
};
