#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxMedianSum(vector<int>& nums) {
        vector<int> a = nums;
        sort(a.begin(), a.end());
        int n = a.size();
        long long total = 0;
        for (int i = 0; i < n / 3; i++) {
            total += a[n - 2 - 2 * i];
        }
        return total;
    }
};
