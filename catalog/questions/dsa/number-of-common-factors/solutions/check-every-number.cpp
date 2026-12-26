#include <algorithm>
using namespace std;

class Solution {
public:
    int commonFactors(int a, int b) {
        int smaller = min(a, b);
        int count = 0;
        for (int x = 1; x <= smaller; x++) {
            int remainderA = a % x;
            int remainderB = b % x;
            if (remainderA == 0 && remainderB == 0) count++;
        }
        return count;
    }
};
