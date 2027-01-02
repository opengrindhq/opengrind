#include <vector>
using namespace std;

class Solution {
public:
    int xorOfDuplicates(vector<int>& nums) {
        int answer = 0;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            int twin = -1;
            for (int j = i + 1; j < n; j++) {
                if (nums[j] == value) {
                    twin = j;
                }
            }
            if (twin != -1) {
                answer ^= value;
            }
        }
        return answer;
    }
};
