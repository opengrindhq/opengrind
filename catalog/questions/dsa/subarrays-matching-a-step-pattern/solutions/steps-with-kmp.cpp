#include <vector>
using namespace std;

class Solution {
public:
    int countMatchingSubarrays(vector<int>& nums, vector<int>& pattern) {
        int n = nums.size(), m = pattern.size();
        vector<int> steps(n - 1);
        for (int i = 0; i + 1 < n; i++) {
            steps[i] = (nums[i + 1] > nums[i]) - (nums[i + 1] < nums[i]);
        }

        vector<int> fail(m, 0);
        int k = 0;
        for (int i = 1; i < m; i++) {
            while (k > 0 && pattern[i] != pattern[k]) {
                k = fail[k - 1];
            }
            if (pattern[i] == pattern[k]) {
                k++;
            }
            fail[i] = k;
        }

        int count = 0;
        k = 0;
        for (int step : steps) {
            while (k > 0 && step != pattern[k]) {
                k = fail[k - 1];
            }
            if (step == pattern[k]) {
                k++;
            }
            if (k == m) {
                count++;
                k = fail[k - 1];
            }
        }
        return count;
    }
};
