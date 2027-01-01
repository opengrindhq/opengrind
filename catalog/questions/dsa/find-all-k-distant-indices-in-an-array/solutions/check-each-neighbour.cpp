#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findKDistantIndices(vector<int>& nums, int key, int k) {
        int n = nums.size();
        vector<int> answer;
        for (int i = 0; i < n; i++) {
            int start = max(0, i - k);
            int end = min(n - 1, i + k);
            for (int j = start; j <= end; j++) {
                if (nums[j] == key) {
                    answer.push_back(i);
                    break;
                }
            }
        }
        return answer;
    }
};
