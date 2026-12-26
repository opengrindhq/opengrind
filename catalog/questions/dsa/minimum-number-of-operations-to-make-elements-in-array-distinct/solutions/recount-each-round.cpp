#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        int steps = 0;
        while (true) {
            // The last step may take fewer than three elements, so never start past the end.
            int from = min(3 * steps, (int)nums.size());
            vector<int> rest(nums.begin() + from, nums.end());
            unordered_set<int> different(rest.begin(), rest.end());
            if (different.size() == rest.size()) return steps;
            steps++;
        }
    }
};
