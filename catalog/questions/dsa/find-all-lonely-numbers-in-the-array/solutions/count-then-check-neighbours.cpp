#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findLonely(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            int seen = counts[x] + 1;
            counts[x] = seen;
        }
        vector<int> lonely;
        for (const auto& entry : counts) {
            int value = entry.first;
            int copies = entry.second;
            int below = value - 1;
            int above = value + 1;
            if (copies == 1 && counts.count(below) == 0 && counts.count(above) == 0) {
                lonely.push_back(value);
            }
        }
        return lonely;
    }
};
