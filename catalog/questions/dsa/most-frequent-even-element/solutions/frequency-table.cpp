#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int mostFrequentEven(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            if (x % 2 == 0) {
                counts[x]++;
            }
        }
        if (counts.empty()) {
            return -1;
        }
        int bestVal = -1;
        int bestCount = -1;
        for (const auto& [val, count] : counts) {
            if (count > bestCount || (count == bestCount && val < bestVal)) {
                bestCount = count;
                bestVal = val;
            }
        }
        return bestVal;
    }
};
