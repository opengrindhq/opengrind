#include <map>
#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& nums, int k) {
        map<long long, long long> counts;
        for (int x : nums) {
            counts[std::gcd(x, k)]++;
        }
        vector<pair<long long, long long>> groups(counts.begin(), counts.end());
        long long total = 0;
        long long kk = k;
        for (size_t a = 0; a < groups.size(); a++) {
            long long g1 = groups[a].first, c1 = groups[a].second;
            if ((g1 * g1) % kk == 0) total += c1 * (c1 - 1) / 2;
            for (size_t b = a + 1; b < groups.size(); b++) {
                long long g2 = groups[b].first, c2 = groups[b].second;
                if ((g1 * g2) % kk == 0) total += c1 * c2;
            }
        }
        return total;
    }
};
