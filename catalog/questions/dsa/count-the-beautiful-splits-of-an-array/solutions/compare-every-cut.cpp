#include <vector>
using namespace std;

class Solution {
public:
    int beautifulSplits(vector<int>& nums) {
        int n = (int)nums.size();
        int count = 0;
        for (int first = 1; first < n - 1; first++) {  // the length of nums1
            for (int second = 1; second < n - first; second++) {  // the length of nums2
                int last = first + second;  // where nums3 starts
                int third = n - last;  // the length of nums3
                // how many elements of nums1 match the start of nums2
                int front = 0;
                if (first <= second) {
                    while (front < first && nums[front] == nums[first + front]) front++;
                }
                // how many elements of nums2 match the start of nums3
                int middle = 0;
                if (second <= third) {
                    while (middle < second && nums[first + middle] == nums[last + middle]) middle++;
                }
                if (front == first || middle == second) count++;
            }
        }
        return count;
    }
};
