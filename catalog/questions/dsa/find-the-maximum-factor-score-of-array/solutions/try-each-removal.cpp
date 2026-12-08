#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& nums) {
        long long best = factorScore(nums, -1);
        for (int i = 0; i < (int)nums.size(); i++) {
            best = max(best, factorScore(nums, i));
        }
        return best;
    }

private:
    // The factor score of the numbers, leaving out the one at index skip (-1 leaves out none).
    long long factorScore(const vector<int>& nums, int skip) {
        long long g = 0, l = 1;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (i == skip) continue;
            long long x = nums[i];
            g = gcd(g, x);
            l = l / gcd(l, x) * x;
        }
        return g * l;
    }
};
