#include <map>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int largestInteger(vector<int>& nums, int k) {
        map<int, int> tally;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            set<int> distinct(nums.begin() + start, nums.begin() + start + k);
            for (int x : distinct) tally[x]++;
        }
        int best = -1;
        for (auto& entry : tally)
            if (entry.second == 1 && entry.first > best) best = entry.first;
        return best;
    }
};
