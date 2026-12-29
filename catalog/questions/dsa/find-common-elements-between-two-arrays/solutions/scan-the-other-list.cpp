#include <vector>
using namespace std;

class Solution {
    int scan(const vector<int>& values, int wanted) {
        int length = values.size();
        for (int position = 0; position < length; position++) {
            if (values[position] == wanted) return position;
        }
        return length;  // not there: every value was compared
    }

public:
    vector<int> findIntersectionValues(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size(), m = nums2.size();
        int answer1 = 0, answer2 = 0;
        for (int x : nums1) {
            int stop2 = scan(nums2, x);
            if (stop2 < m) answer1++;
        }
        for (int y : nums2) {
            int stop1 = scan(nums1, y);
            if (stop1 < n) answer2++;
        }
        return {answer1, answer2};
    }
};
