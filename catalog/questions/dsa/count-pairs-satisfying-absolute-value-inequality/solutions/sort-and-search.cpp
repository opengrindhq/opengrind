#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& nums) {
        vector<long long> sizes;
        for (int x : nums) sizes.push_back(llabs((long long)x));
        sort(sizes.begin(), sizes.end());
        long long total = 0;
        int n = sizes.size();
        for (int i = 0; i < n; i++) {
            long long limit = 2 * sizes[i];
            int end = upper_bound(sizes.begin(), sizes.end(), limit) - sizes.begin();
            int passing = end - i - 1;
            total += passing;
        }
        return total;
    }
};
