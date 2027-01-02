#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        vector<int> left = nums;
        int adds = 0, doublings = 0;
        while (*max_element(left.begin(), left.end()) > 0) {
            // A doubling leaves every entry even, so an odd entry was added to since. Undo that add.
            vector<int> even = left;
            for (int& x : even) {
                int odd = x & 1;
                adds += odd;
                x -= odd;
            }
            left = even;
            if (*max_element(even.begin(), even.end()) > 0) {
                // Every entry is even, so undo one doubling of the whole array.
                for (int& x : left) x /= 2;
                doublings++;
            }
        }
        return adds + doublings;
    }
};
