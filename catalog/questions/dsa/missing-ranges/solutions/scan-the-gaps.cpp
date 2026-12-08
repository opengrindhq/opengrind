#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findMissingRanges(vector<int>& nums, int lower, int upper) {
        vector<vector<int>> out;
        long long want = lower;
        for (int num : nums) {
            if (num > want) out.push_back({(int)want, num - 1});
            want = (long long)num + 1;
        }
        if (want <= upper) out.push_back({(int)want, upper});
        return out;
    }
};
