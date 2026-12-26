#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countKDifference(vector<int>& nums, int k) {
        unordered_map<int, int> copies;
        for (int x : nums) copies[x]++;
        long long pairs = 0;
        for (const auto& [value, count] : copies) {
            // Look only k above, never k below: each pair is counted once, from its smaller value.
            int partner = value + k;
            auto found = copies.find(partner);
            int matches = found == copies.end() ? 0 : found->second;
            long long added = (long long)count * matches;
            pairs += added;
        }
        return (int)pairs;
    }
};
