#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countEqualDigitSumPairs(vector<int>& nums) {
        unordered_map<int, long long> seen;
        long long pairs = 0;
        for (int x : nums) {
            int s = 0;
            for (int y = x; y > 0; y /= 10) s += y % 10;
            pairs += seen[s];
            seen[s]++;
        }
        return pairs > 0 ? pairs : -1;
    }
};
