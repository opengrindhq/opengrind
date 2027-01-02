#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestEqualPrefix(vector<int>& nums) {
        unordered_map<int, int> count;
        int best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int size = i + 1;
            count[nums[i]]++;
            for (auto& tried : count) {
                int v = tried.first;
                unordered_set<int> left; // the different counts left after one copy of v goes
                for (auto& entry : count) {
                    int c = entry.second;
                    if (entry.first == v) c--;
                    if (c > 0) left.insert(c);
                }
                if (left.size() <= 1) {
                    best = size;
                    break;
                }
            }
        }
        return best;
    }
};
