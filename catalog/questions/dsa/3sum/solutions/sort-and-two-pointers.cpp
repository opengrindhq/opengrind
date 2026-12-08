#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> threeSum(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        vector<vector<int>> answer;
        for (int i = 0; i + 2 < n; i++) {
            if (i > 0 && values[i] == values[i - 1]) {
                continue;
            }
            int left = i + 1, right = n - 1;
            while (left < right) {
                int total = values[i] + values[left] + values[right];
                if (total < 0) {
                    left++;
                } else if (total > 0) {
                    right--;
                } else {
                    answer.push_back({values[i], values[left], values[right]});
                    left++;
                    right--;
                    while (left < right && values[left] == values[left - 1]) left++;
                    while (left < right && values[right] == values[right + 1]) right--;
                }
            }
        }
        return answer;
    }
};
