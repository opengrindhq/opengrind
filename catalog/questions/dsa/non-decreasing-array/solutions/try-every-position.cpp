#include <vector>
using namespace std;

class Solution {
public:
    bool checkPossibility(vector<int>& nums) {
        int n = nums.size();
        for (int skip = 0; skip < n; skip++) {
            vector<int> rest = nums;
            rest.erase(rest.begin() + skip);
            int drop = -1;
            for (int j = 0; j + 1 < (int)rest.size(); j++) {
                if (rest[j] > rest[j + 1]) {
                    drop = j;
                    break;
                }
            }
            if (drop == -1) {
                return true;
            }
        }
        return false;
    }
};
