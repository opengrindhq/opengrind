#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findLHS(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            counts[x]++;
        }
        int best = 0;
        for (auto& entry : counts) {
            auto next = counts.find(entry.first + 1);
            if (next != counts.end()) {
                best = max(best, entry.second + next->second);
            }
        }
        return best;
    }
};
