#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findErrorNums(vector<int>& nums) {
        int n = (int)nums.size();
        vector<int> seen(n + 1, 0);
        for (int x : nums) {
            seen[x]++;
        }
        int dup = 0, missing = 0;
        for (int v = 1; v <= n; v++) {
            if (seen[v] == 2) {
                dup = v;
            } else if (seen[v] == 0) {
                missing = v;
            }
        }
        return {dup, missing};
    }
};
