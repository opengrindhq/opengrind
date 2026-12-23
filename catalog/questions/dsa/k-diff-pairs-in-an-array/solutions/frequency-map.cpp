#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findPairs(vector<int>& nums, int k) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            counts[x]++;
        }
        int pairs = 0;
        for (auto& entry : counts) {
            int value = entry.first;
            int count = entry.second;
            if (k == 0) {
                // The partner is the same value, so it has to appear twice.
                if (count > 1) {
                    pairs++;
                }
            } else {
                int partner = value + k;
                if (counts.count(partner)) {
                    pairs++;
                }
            }
        }
        return pairs;
    }
};
