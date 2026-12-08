#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    long long countExcellentPairs(vector<int>& nums, int k) {
        set<int> distinct(nums.begin(), nums.end());
        vector<long long> counts(31, 0);
        for (int value : distinct) {
            counts[__builtin_popcount(value)]++;
        }
        long long total = 0;
        for (int a = 0; a < 31; a++) {
            for (int b = 0; b < 31; b++) {
                // The OR and AND of two values together carry the same 1 bits as the two values themselves.
                if (a + b >= k) {
                    total += counts[a] * counts[b];
                }
            }
        }
        return total;
    }
};
