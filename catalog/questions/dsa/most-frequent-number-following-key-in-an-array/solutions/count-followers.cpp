#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int mostFrequent(vector<int>& nums, int key) {
        unordered_map<int, int> counts;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            if (nums[i] == key) {
                counts[nums[i + 1]]++;
            }
        }
        int best = -1;
        int bestCount = 0;
        for (const auto& entry : counts) {
            if (entry.second > bestCount) {
                bestCount = entry.second;
                best = entry.first;
            }
        }
        return best;
    }
};
