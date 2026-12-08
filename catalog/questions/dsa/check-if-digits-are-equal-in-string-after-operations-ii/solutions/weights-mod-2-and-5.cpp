#include <string>
using namespace std;

class Solution {
public:
    bool hasSameDigits(string s) {
        int m = (int)s.size() - 2;
        int pascal5[5][5] = {{1, 0, 0, 0, 0}, {1, 1, 0, 0, 0}, {1, 2, 1, 0, 0}, {1, 3, 3, 1, 0}, {1, 4, 1, 4, 1}};
        int first2 = 0, second2 = 0, first5 = 0, second5 = 0;
        for (int i = 0; i <= m; i++) {
            int x = s[i] - '0', y = s[i + 1] - '0';
            if ((i & m) == i) {
                first2 += x;
                second2 += y;
            }
            int w = 1, a = m, b = i;
            while (b > 0) {
                if (b % 5 > a % 5) {
                    w = 0;
                    break;
                }
                w = w * pascal5[a % 5][b % 5] % 5;
                a /= 5;
                b /= 5;
            }
            first5 += w * x;
            second5 += w * y;
        }
        return first2 % 2 == second2 % 2 && first5 % 5 == second5 % 5;
    }
};
