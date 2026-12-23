#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> fourSum(vector<int>& nums, int target) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        vector<vector<int>> answer;
        for (int i = 0; i < n - 3; i++) {
            bool repeat = i > 0 && values[i] == values[i - 1];
            if (repeat) {  // every group that starts with this value is already found
                continue;
            }
            for (int j = i + 1; j < n - 2; j++) {
                bool repeatPair = j > i + 1 && values[j] == values[j - 1];
                if (repeatPair) {  // every group with this fixed pair is already found
                    continue;
                }
                int left = j + 1, right = n - 1;
                while (left < right) {
                    int low = values[left], high = values[right];
                    long long total = (long long)values[i] + values[j] + low + high;
                    if (total < target) {
                        left++;
                    } else if (total > target) {
                        right--;
                    } else {
                        answer.push_back({values[i], values[j], low, high});
                        left++;
                        right--;
                        // Pass every copy of the two values just used.
                        while (left < right && values[left] == values[left - 1]) {
                            left++;
                        }
                        while (left < right && values[right] == values[right + 1]) {
                            right--;
                        }
                    }
                }
            }
        }
        return answer;
    }
};
