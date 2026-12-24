#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxOperations(vector<int>& nums, int k) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            counts[x]++;
        }
        int operations = 0;
        for (auto& entry : counts) {
            int x = entry.first;
            int countX = entry.second;
            int partner = k - x;
            // Look before reading: reading a missing key would add it while we loop.
            int countPartner = counts.count(partner) ? counts[partner] : 0;
            int pairs = 0;  // a pair is counted once, at the smaller value
            if (x == partner) {
                pairs = countX / 2;  // each pair takes two copies
            } else if (x < partner) {
                pairs = min(countX, countPartner);
            }
            operations += pairs;
        }
        return operations;
    }
};
