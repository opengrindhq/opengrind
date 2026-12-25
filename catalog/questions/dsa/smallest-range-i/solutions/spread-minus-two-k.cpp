#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestRangeI(vector<int>& nums, int k) {
        int smallest = nums[0];
        int largest = nums[0];
        for (int value : nums) {
            smallest = min(smallest, value);
            largest = max(largest, value);
        }
        // The smallest value can rise by k at most, and the largest can drop by k at most.
        int raised = smallest + k;
        int lowered = largest - k;
        int gap = lowered - raised;
        // Below zero, the two have passed each other, so every value can become the same number.
        int answer = max(0, gap);
        return answer;
    }
};
