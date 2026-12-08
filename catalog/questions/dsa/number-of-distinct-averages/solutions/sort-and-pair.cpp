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
            sums.insert(ordered[i] + ordered[n - 1 - i]);
        }
        return sums.size();
    }
};
