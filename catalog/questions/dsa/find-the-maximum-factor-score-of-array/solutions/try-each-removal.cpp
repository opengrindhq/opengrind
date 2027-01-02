#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& nums) {
        int n = nums.size();
        long long best = 0;
        for (int skip = -1; skip < n; skip++) {  // -1 drops nothing
            long long g = 0, l = 1;
            for (int i = 0; i < n; i++) {
                if (i == skip) continue;
                long long x = nums[i];
                g = gcd(g, x);
                l = l / gcd(l, x) * x;
            }
            long long score = g * l;
            best = max(best, score);
        }
        return best;
    }
};
