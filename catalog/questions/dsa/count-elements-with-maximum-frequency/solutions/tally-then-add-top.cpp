#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequencyElements(vector<int>& nums) {
        unordered_map<int, int> tally;
        for (int x : nums) tally[x]++;
        int top = 0;
        for (auto& entry : tally) top = max(top, entry.second);
        int total = 0;
        for (auto& entry : tally) {
            if (entry.second == top) total += entry.second;
        }
        return total;
    }
};
