#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int triangleNumber(vector<int>& nums) {
        int count = 0;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int three[3] = {nums[i], nums[j], nums[k]};
                    sort(three, three + 3);
                    int shortest = three[0], mid = three[1], longest = three[2];
                    int total = shortest + mid;
                    if (total > longest) count++;
                }
            }
        }
        return count;
    }
};
