#include <vector>
using namespace std;

class Solution {
public:
    int countSubarrays(vector<int>& nums) {
        int count = 0;
        int n = (int)nums.size();
        for (int start = 0; start < n; start++) {
            int end = start + 4;
            if (end < n) {
                count++;
            }
        }
        return count;
    }
};
