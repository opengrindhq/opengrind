#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findDisappearedNumbers(vector<int>& nums) {
        int n = nums.size();
        vector<bool> seen(n + 1, false);
        for (int x : nums) seen[x] = true;
        vector<int> missing;
        for (int v = 1; v <= n; v++) {
            if (!seen[v]) missing.push_back(v);
        }
        return missing;
    }
};
