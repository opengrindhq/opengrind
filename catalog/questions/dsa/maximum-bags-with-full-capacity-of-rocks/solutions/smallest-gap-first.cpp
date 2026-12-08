#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumBags(vector<int>& capacity, vector<int>& rocks, int additionalRocks) {
        // How many more rocks each bag needs to be full, cheapest first.
        int n = capacity.size();
        vector<long long> gaps(n);
        for (int i = 0; i < n; i++) gaps[i] = (long long)capacity[i] - rocks[i];
        sort(gaps.begin(), gaps.end());

        long long left = additionalRocks;
        int full = 0;
        for (long long gap : gaps) {
            if (gap > left) break;
            left -= gap;
            full++;
        }
        return full;
    }
};
