#include <algorithm>
using namespace std;

class Solution {
public:
    int minimizeSet(int divisor1, int divisor2, int uniqueCnt1, int uniqueCnt2) {
        int limit = 0;
        int only1 = 0, only2 = 0, either = 0;  // numbers up to limit that only list 1, only list 2, or either list can hold
        while (true) {
            limit++;
            if (limit % divisor1 != 0 && limit % divisor2 != 0) either++;
            else if (limit % divisor1 != 0) only1++;
            else if (limit % divisor2 != 0) only2++;
            int missing1 = max(0, uniqueCnt1 - only1);
            int missing2 = max(0, uniqueCnt2 - only2);
            int missing = missing1 + missing2;
            if (missing <= either) return limit;
        }
    }
};
