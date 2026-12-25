#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minSubsetDifference(vector<int>& arr) {
        int n = (int)arr.size();
        int total = 0;
        for (int x : arr) total += x;
        int best = total;
        // Up to 100 elements need up to 100 bits, more than a long long has.
        unsigned __int128 one = 1;
        for (unsigned __int128 mask = 0; mask < (one << n); mask++) {
            // Bit i of the mask says whether element i goes in this group.
            int group = 0;
            for (int i = 0; i < n; i++)
                if (mask >> i & 1) group += arr[i];
            int other = total - group;
            int gap = abs(other - group);
            best = min(best, gap);
        }
        return best;
    }
};
