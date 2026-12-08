#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countZerosBetweenOnes(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        vector<int> prefix(n + 1, 0), nextOne(n + 1, n), prevOne(n, -1);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        for (int i = n - 1; i >= 0; i--) nextOne[i] = nums[i] == 1 ? i : nextOne[i + 1];
        int last = -1;
        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) last = i;
            prevOne[i] = last;
        }
        vector<int> result;
        for (auto& q : queries) {
            int first = nextOne[q[0]], right = q[1];
            if (first > right) { result.push_back(0); continue; }
            int lastOne = prevOne[right];
            int ones = prefix[lastOne + 1] - prefix[first];
            result.push_back((lastOne - first + 1) - ones);
        }
        return result;
    }
};
