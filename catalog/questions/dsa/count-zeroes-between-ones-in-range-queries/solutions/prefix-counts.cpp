#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countZerosBetweenOnes(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        // prefix[i] is how many 1s sit before index i.
        vector<int> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        // nextOne[i] is the nearest 1 at or after index i, or n if there is none.
        vector<int> nextOne(n + 1, n);
        for (int i = n - 1; i >= 0; i--) nextOne[i] = nums[i] == 1 ? i : nextOne[i + 1];
        // prevOne[i] is the nearest 1 at or before index i, or -1 if there is none.
        vector<int> prevOne(n, -1);
        int last = -1;
        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) last = i;
            prevOne[i] = last;
        }
        vector<int> result;
        for (auto& q : queries) {
            int l = q[0], r = q[1];
            int first = nextOne[l];
            if (first > r) {
                result.push_back(0);
                continue;
            }
            int lastOne = prevOne[r];
            int upToLast = prefix[lastOne + 1];
            int beforeFirst = prefix[first];
            int ones = upToLast - beforeFirst;
            int span = lastOne - first + 1;
            result.push_back(span - ones);
        }
        return result;
    }
};
