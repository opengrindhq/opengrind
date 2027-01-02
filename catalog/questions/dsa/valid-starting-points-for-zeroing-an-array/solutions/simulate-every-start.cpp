#include <vector>
using namespace std;

class Solution {
public:
    int countValidSelections(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        for (int start = 0; start < n; start++) {
            if (nums[start] != 0) continue;
            for (int direction : {1, -1}) {
                vector<int> work = nums;
                int curr = start, step = direction;
                while (0 <= curr && curr < n) {
                    if (work[curr] == 0) {
                        curr += step;
                    } else {
                        work[curr] -= 1;
                        step = -step;
                        curr += step;
                    }
                }
                bool allZero = true;
                for (int x : work) {
                    if (x != 0) allZero = false;
                }
                if (allZero) count += 1;
            }
        }
        return count;
    }
};
