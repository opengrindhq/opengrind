#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long countExcellentPairs(vector<int>& nums, int k) {
        unordered_set<int> distinct(nums.begin(), nums.end());
        vector<long long> counts(31, 0);
        for (int value : distinct) {
            int ones = __builtin_popcount(value);
            counts[ones]++;
        }
        // Only the groups that hold a value can make a pair.
        vector<int> groups;
        for (int ones = 0; ones < 31; ones++) {
            if (counts[ones] > 0) {
                groups.push_back(ones);
            }
        }
        long long total = 0;
        for (int a : groups) {
            for (int b : groups) {
                // The OR and AND of two values together carry the same 1 bits as the two values themselves.
                int score = a + b;
                long long pairs = counts[a] * counts[b];
                if (score >= k) {
                    total += pairs;
                }
            }
        }
        return total;
    }
};
