#include <vector>
using namespace std;

class Solution {
public:
    vector<int> lastVisitedIntegers(vector<int>& nums) {
        vector<int> seen;  // positives in arrival order, so the newest is last
        vector<int> ans;
        int dashes = 0;  // -1s in the current run
        for (int x : nums) {
            if (x == -1) {
                dashes++;
                ans.push_back(dashes <= (int)seen.size() ? seen[seen.size() - dashes] : -1);
            } else {
                seen.push_back(x);
                dashes = 0;
            }
        }
        return ans;
    }
};
