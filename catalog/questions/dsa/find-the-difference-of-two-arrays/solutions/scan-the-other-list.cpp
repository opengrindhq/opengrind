#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    int scan(const vector<int>& values, int wanted) {
        int n = values.size();
        for (int position = 0; position < n; position++) {
            if (values[position] == wanted) return position;
        }
        return n;  // not there: every value was compared
    }

public:
    vector<vector<int>> findDifference(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size(), m = nums2.size();
        vector<int> only1, only2;
        for (int x : nums1) {
            int stop2 = scan(nums2, x);
            bool kept = find(only1.begin(), only1.end(), x) != only1.end();
            if (stop2 == m && !kept) only1.push_back(x);
        }
        for (int y : nums2) {
            int stop1 = scan(nums1, y);
            bool kept = find(only2.begin(), only2.end(), y) != only2.end();
            if (stop1 == n && !kept) only2.push_back(y);
        }
        return {only1, only2};
    }
};
