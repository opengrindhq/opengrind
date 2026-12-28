#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minPalindromeGap(int x) {
        long long limit = 1;  // the first number with one more bit than x
        while (limit <= x) limit *= 2;
        for (long long total = (long long)x + 1; total < limit; total++) {
            int y = (int)(total - x);
            string forwards;
            for (long long v = total; v > 0; v /= 2) forwards.push_back(v % 2 ? '1' : '0');
            reverse(forwards.begin(), forwards.end());
            string backwards(forwards.rbegin(), forwards.rend());
            if (forwards == backwards) return y;
        }
        return -1;
    }
};
