#include <vector>
using namespace std;

class Solution {
public:
    int countMatchingSubarrays(vector<int>& nums, vector<int>& pattern) {
        // Only the direction of each step matters: -1, 0 or 1.
        vector<int> signs;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            signs.push_back((nums[i + 1] > nums[i]) - (nums[i + 1] < nums[i]));
        }
        int m = pattern.size();
        // fail[i]: the length of the longest proper prefix of the pattern that also ends at position i.
        vector<int> fail(m, 0);
        int k = 0;
        for (int i = 1; i < m; i++) {
            while (k > 0 && pattern[i] != pattern[k]) k = fail[k - 1];
            if (pattern[i] == pattern[k]) k++;
            fail[i] = k;
        }
        int count = 0;
        k = 0;
        for (int s : signs) {
            while (k > 0 && s != pattern[k]) k = fail[k - 1];
            if (s == pattern[k]) k++;
            if (k == m) {
                count++;
                k = fail[k - 1];
            }
        }
        return count;
    }
};
