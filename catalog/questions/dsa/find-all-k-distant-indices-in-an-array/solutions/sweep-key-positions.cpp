#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findKDistantIndices(vector<int>& nums, int key, int k) {
        int n = nums.size();
        vector<int> keyPositions;
        for (int j = 0; j < n; j++) {
            if (nums[j] == key) {
                keyPositions.push_back(j);
            }
        }
        vector<int> answer;
        size_t p = 0;
        for (int i = 0; i < n; i++) {
            while (p < keyPositions.size() && keyPositions[p] < i - k) {
                p++;
            }
            if (p < keyPositions.size() && keyPositions[p] <= i + k) {
                answer.push_back(i);
            }
        }
        return answer;
    }
};
