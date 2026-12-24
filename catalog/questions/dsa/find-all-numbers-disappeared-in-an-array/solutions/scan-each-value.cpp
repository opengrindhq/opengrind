#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findDisappearedNumbers(vector<int>& nums) {
        int n = nums.size();
        vector<int> missing;
        for (int v = 1; v <= n; v++) {
            int i = 0;
            while (i < n && nums[i] != v) i++;
            if (i == n) missing.push_back(v);
        }
        return missing;
    }
};
