#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mostCompetitive(vector<int>& nums, int k) {
        vector<int> picks;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            int rest = n - i; // values still to read, this one included
            while (!picks.empty() && picks.back() > value) {
                int below = (int)picks.size() - 1;
                int longest = below + rest; // the longest list we could still build without the top pick
                if (longest < k) {
                    break;
                }
                picks.pop_back();
            }
            if ((int)picks.size() < k) {
                picks.push_back(value);
            }
        }
        return picks;
    }
};
