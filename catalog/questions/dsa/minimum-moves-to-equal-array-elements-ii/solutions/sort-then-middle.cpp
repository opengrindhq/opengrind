#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves2(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int middle = (int)ordered.size() / 2;
        long long target = ordered[middle]; // as many positions before it as after, or one more before
        long long total = 0;
        for (long long x : ordered) {
            long long walk = llabs(x - target);
            total += walk;
        }
        return total;
    }
};
