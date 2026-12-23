#include <vector>
using namespace std;

class Solution {
public:
    void merge(vector<int>& nums1, int m, vector<int>& nums2, int n) {
        // From i + 1 to write, nums1 has one free slot for each value still waiting in nums2.
        int i = m - 1, j = n - 1, write = m + n - 1;
        while (j >= 0) {
            int value;
            if (i >= 0 && nums1[i] > nums2[j]) {
                value = nums1[i--];
            } else {
                value = nums2[j--];
            }
            nums1[write--] = value;
        }
    }
};
