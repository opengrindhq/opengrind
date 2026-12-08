#include <vector>
using namespace std;

class Solution {
public:
    int maxProductDifference(vector<int>& nums) {
        int big1 = 0, big2 = 0;
        int small1 = 1000000000, small2 = 1000000000;
        for (int x : nums) {
            if (x > big1) {
                big2 = big1;
                big1 = x;
            } else if (x > big2) {
                big2 = x;
            }
            if (x < small1) {
                small2 = small1;
                small1 = x;
            } else if (x < small2) {
                small2 = x;
            }
        }
        return big1 * big2 - small1 * small2;
    }
};
