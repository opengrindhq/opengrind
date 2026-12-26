#include <vector>
using namespace std;

class Solution {
public:
    int maxProductDifference(vector<int>& nums) {
        int big1 = 0, big2 = 0;
        const int INF = 1000000000;  // above every allowed value
        int small1 = INF, small2 = INF;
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
        int bigProduct = big1 * big2;
        int smallProduct = small1 * small2;
        int difference = bigProduct - smallProduct;
        return difference;
    }
};
