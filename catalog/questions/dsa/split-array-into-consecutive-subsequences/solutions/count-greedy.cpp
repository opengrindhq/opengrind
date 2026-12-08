#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPossible(vector<int>& nums) {
        map<int, int> unused, runsEnding;
        for (int x : nums) unused[x]++;
        for (int x : nums) {
            if (unused[x] == 0) continue;  // already placed inside a run that started earlier
            unused[x]--;
            if (runsEnding[x - 1] > 0) {
                runsEnding[x - 1]--;
                runsEnding[x]++;
            } else if (unused[x + 1] > 0 && unused[x + 2] > 0) {
                unused[x + 1]--;
                unused[x + 2]--;
                runsEnding[x + 2]++;
            } else {
                return false;
            }
        }
        return true;
    }
};
