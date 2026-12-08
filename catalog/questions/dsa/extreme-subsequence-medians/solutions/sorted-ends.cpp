#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> extremeMedians(vector<int>& nums, int k) {
        vector<int> s(nums);
        sort(s.begin(), s.end());
        int n = s.size();
        int m = (k - 1) / 2;
        return {s[n - k + m], s[m]};
    }
};
