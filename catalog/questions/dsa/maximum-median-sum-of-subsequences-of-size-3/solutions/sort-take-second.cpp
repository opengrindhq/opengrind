#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxMedianSum(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        long long total = 0;
        for (int i = 0; i < n / 3; i++) {
            int mid = n - 2 - 2 * i; // its larger neighbour, at mid + 1, is the partner above it
            int median = ordered[mid];
            total += median;
        }
        return total;
    }
};
