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
        for (auto& kv : counts) {
            if (k == 0) {
                if (kv.second > 1) {
                    pairs++;
                }
            } else if (counts.count(kv.first + k)) {
                pairs++;
            }
        }
        return pairs;
    }
};
