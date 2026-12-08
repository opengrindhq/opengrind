#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumLength(vector<int>& nums) {
        int evens = 0, odds = 0, blocks = 0, previous = -1;
        for (int x : nums) {
            int parity = x % 2;
            if (parity == 0) {
                evens++;
            } else {
                odds++;
            }
            if (parity != previous) {
                // A new block of equal parity starts here.
                blocks++;
                previous = parity;
            }
        }
        return max(evens, max(odds, blocks));
    }
};
