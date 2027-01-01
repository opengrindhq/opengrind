#include <map>
#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& nums, int k) {
        // Only the part of each number that it shares with k decides whether a pair works.
        map<long long, long long> counts;
        for (int x : nums) {
            int shared = std::gcd(x, k);
            counts[shared]++;
        }

        vector<pair<long long, long long>> groups(counts.begin(), counts.end());
        long long total = 0;
        for (size_t a = 0; a < groups.size(); a++) {
            long long g1 = groups[a].first, c1 = groups[a].second;
            for (size_t b = a; b < groups.size(); b++) {
                long long g2 = groups[b].first, c2 = groups[b].second;
                long long product = g1 * g2;
                long long pairs = 0;
                if (product % k == 0) {
                    pairs = a == b ? c1 * (c1 - 1) / 2 : c1 * c2;
                }
                total += pairs;
            }
        }
        return total;
    }
};
