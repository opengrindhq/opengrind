#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int thirdMax(vector<int>& nums) {
        long long top[3] = {LLONG_MIN, LLONG_MIN, LLONG_MIN};
        for (int x : nums) {
            long long v = x;
            if (v == top[0] || v == top[1] || v == top[2]) continue;
            if (v > top[0]) {
                top[2] = top[1];
                top[1] = top[0];
                top[0] = v;
            } else if (v > top[1]) {
                top[2] = top[1];
                top[1] = v;
            } else if (v > top[2]) {
                top[2] = v;
            }
        }
        return (int)(top[2] == LLONG_MIN ? top[0] : top[2]);
    }
};
