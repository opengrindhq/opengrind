#include <vector>
using namespace std;

class Solution {
public:
    bool checkArray(vector<int>& nums, int k) {
        int n = nums.size();
        // ends[i]: how many blocks stop just before position i (they started k positions earlier).
        vector<int> ends(n + 1, 0);
        int cur = 0;
        for (int i = 0; i < n; i++) {
            int covering = cur - ends[i];
            int need = nums[i] - covering;
            if (need < 0) return false;
            if (need > 0) {
                if (i + k > n) return false;
                ends[i + k] += need;
            }
            cur = covering + need;
        }
        return true;
    }
};
