#include <vector>
using namespace std;

class Solution {
public:
    int mostFrequent(vector<int>& nums, int key) {
        int n = nums.size();
        int best = -1, most = 0;
        for (int t = 0; t < n; t++) {
            int value = nums[t];
            int count = 0;
            for (int i = 0; i < n - 1; i++) {  // the last number has nothing after it
                if (nums[i] == key && nums[i + 1] == value) {
                    count++;
                }
            }
            if (count > most) {
                best = value;
                most = count;
            }
        }
        return best;
    }
};
