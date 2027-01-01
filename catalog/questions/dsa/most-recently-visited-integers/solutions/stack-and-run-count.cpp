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
                int place = (int)seen.size() - dashes;  // where the answer sits in seen, if it exists
                int answer = place >= 0 ? seen[place] : -1;
                ans.push_back(answer);
            } else {
                seen.push_back(x);
                dashes = 0;
            }
        }
        return ans;
    }
};
