#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums, int target) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        int count = 0;
        int left = 0, right = (int)values.size() - 1;
        while (left < right) {
            int partners = right - left; // every position after left, up to right
            int pairSum = values[left] + values[right];
            if (pairSum < target) {
                // Below the target with the largest partner left, so below it with every partner left.
                count += partners;
                left++;
            } else {
                right--;
            }
        }
        return count;
    }
};
