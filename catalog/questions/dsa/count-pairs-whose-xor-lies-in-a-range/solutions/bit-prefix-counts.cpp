#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums, int low, int high) {
        long long belowHigh = pairsBelow(nums, high + 1);
        long long belowLow = pairsBelow(nums, low);
        return (int)(belowHigh - belowLow);
    }

private:
    // An XOR is below `limit` when, at the first digit where they differ, the limit has a 1 and the XOR a 0.
    // So for each 1 in the limit, count the XORs that match the limit before it and have a 0 there.
    long long pairsBelow(const vector<int>& nums, int limit) {
        long long total = 0;
        for (int b = 15; b >= 0; b--) {  // every limit here is below 2^16
            int digit = (limit >> b) & 1;
            if (digit == 0) continue;
            int want = (limit >> b) ^ 1;  // the first digits such an XOR has
            unordered_map<int, long long> counts;  // how many numbers share each set of first digits
            for (int v : nums) counts[v >> b]++;
            long long found = 0;
            if (want == 0) {
                for (auto& entry : counts) found += entry.second * (entry.second - 1) / 2;
            } else {
                for (auto& entry : counts) {
                    auto match = counts.find(entry.first ^ want);
                    if (match != counts.end()) found += entry.second * match->second;
                }
                found /= 2;  // each pair was met from both sides
            }
            total += found;
        }
        return total;
    }
};
