#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int n = nums.size();
        vector<int> starts;
        for (int i = 0; i < n; i++) {
            int covering = 0;
            for (int s : starts) {
                if (s <= i && i <= s + 2) covering++;
            }
            int reads = (nums[i] + covering) % 2;
            if (reads == 0) {
                if (i + 2 >= n) return -1;
                starts.push_back(i);
            }
        }
        return starts.size();
    }
};
