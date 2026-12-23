#include <algorithm>
#include <limits>
#include <vector>
using namespace std;

class Solution {
public:
    double findMedianSortedArrays(vector<int>& nums1, vector<int>& nums2) {
        // Search the cut in the shorter list; the cut in the longer list follows from it.
        if (nums1.size() > nums2.size()) swap(nums1, nums2);
        int m = (int)nums1.size(), n = (int)nums2.size();
        int half = (m + n + 1) / 2;
        const double inf = numeric_limits<double>::infinity();
        int lo = 0, hi = m;
        while (true) {
            int i = (lo + hi) / 2;
            int j = half - i;
            double left1 = i > 0 ? nums1[i - 1] : -inf;
            double right1 = i < m ? nums1[i] : inf;
            double left2 = j > 0 ? nums2[j - 1] : -inf;
            double right2 = j < n ? nums2[j] : inf;
            if (left1 <= right2 && left2 <= right1) {
                double left_max = max(left1, left2);
                if ((m + n) % 2 == 1) return left_max;
                double right_min = min(right1, right2);
                return (left_max + right_min) / 2.0;
            }
            if (left1 > right2) hi = i - 1;
            else lo = i + 1;
        }
    }
};
