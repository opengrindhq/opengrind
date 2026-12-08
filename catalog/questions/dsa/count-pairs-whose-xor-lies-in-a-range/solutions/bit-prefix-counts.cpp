#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums, int low, int high) {
        return (int)(pairsBelow(nums, high + 1) - pairsBelow(nums, low));
    }

private:
    // Pairs whose XOR is below `limit`. For each set bit b of the limit, count the pairs that match the limit
    // above b and have a 0 at b, by grouping the values after dropping their lowest b bits.
    long long pairsBelow(const vector<int>& nums, int limit) {
        long long total = 0;
        for (int b = 0; b < 16; b++) {
            if (!((limit >> b) & 1)) continue;
            int want = (limit >> b) ^ 1;
            unordered_map<int, long long> counts;
            for (int v : nums) counts[v >> b]++;
            if (want == 0) {
                for (auto &entry : counts) total += entry.second * (entry.second - 1) / 2;
            } else {
                long long ordered = 0;
                for (auto &entry : counts) {
                    auto match = counts.find(entry.first ^ want);
                    if (match != counts.end()) ordered += entry.second * match->second;
                }
                total += ordered / 2;
            }
        }
        return total;
    }
};
