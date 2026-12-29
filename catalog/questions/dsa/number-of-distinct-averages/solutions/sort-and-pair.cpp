#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctAverages(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        set<int> sums;
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i;
            int low = ordered[i], high = ordered[j];
            int total = low + high;
            sums.insert(total);
        }
        return sums.size();
    }
};
