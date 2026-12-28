#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool xorGame(vector<int>& nums) {
        int size = nums.size();
        int total = 0;
        for (int x : nums) total ^= x;
        if (total == 0) return true;

        vector<bool> erased(size, false);
        for (int turn = 0;; turn++) {
            string player = turn % 2 == 0 ? "Alice" : "Bob";
            int safe = -1;
            for (int i = 0; i < size; i++) {
                if (erased[i]) continue;
                int left = total ^ nums[i];
                if (left != 0 && safe == -1) safe = i;
            }
            if (safe == -1) return player == "Bob";
            int pick = nums[safe];
            erased[safe] = true;
            total ^= pick;
        }
    }
};
