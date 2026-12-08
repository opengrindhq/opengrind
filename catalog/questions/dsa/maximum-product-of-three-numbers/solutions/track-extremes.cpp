#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumProduct(vector<int>& nums) {
        int t1 = INT_MIN, t2 = INT_MIN, t3 = INT_MIN;
        int m1 = INT_MAX, m2 = INT_MAX;
        for (int x : nums) {
            if (x > t1) { t3 = t2; t2 = t1; t1 = x; }
            else if (x > t2) { t3 = t2; t2 = x; }
            else if (x > t3) { t3 = x; }
            if (x < m1) { m2 = m1; m1 = x; }
            else if (x < m2) { m2 = x; }
        }
        return max(t1 * t2 * t3, m1 * m2 * t1);
    }
};
