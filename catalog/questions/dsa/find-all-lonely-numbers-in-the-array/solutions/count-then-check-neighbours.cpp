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
            int x = entry.first;
            if (entry.second == 1 && counts.count(x - 1) == 0 && counts.count(x + 1) == 0) {
                lonely.push_back(x);
            }
        }
        return lonely;
    }
};
