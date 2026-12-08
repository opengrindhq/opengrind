#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves2(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        long long target = ordered[ordered.size() / 2];
        long long total = 0;
        for (int x : ordered) total += llabs((long long)x - target);
        return total;
    }
};
