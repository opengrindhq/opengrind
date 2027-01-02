#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findLonely(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            counts[x]++;
        }
        vector<int> lonely;
        for (const auto& entry : counts) {
            int value = entry.first;
            int below = value - 1;
            int above = value + 1;
            if (entry.second == 1 && counts.count(below) == 0 && counts.count(above) == 0) {
                lonely.push_back(value);
            }
        }
        return lonely;
    }
};
