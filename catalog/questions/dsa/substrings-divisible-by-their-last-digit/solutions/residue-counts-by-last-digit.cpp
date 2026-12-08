#include <string>
using namespace std;

class Solution {
public:
    long long countSubstrings(string s) {
        long long total = 0;
        int seen3[3] = {1, 0, 0};
        int seen9[9] = {1, 0, 0, 0, 0, 0, 0, 0, 0};
        int seen7[7] = {1, 0, 0, 0, 0, 0, 0};
        int sum9 = 0, weighted7 = 0, power5 = 1;
        for (int i = 0; i < (int)s.size(); i++) {
            int d = s[i] - '0';
            sum9 = (sum9 + d) % 9;
            weighted7 = (weighted7 + d * power5) % 7;
            power5 = power5 * 5 % 7;
            if (d != 0) {
                if (d == 1 || d == 2 || d == 5) {
                    total += i + 1;
                } else if (d == 3 || d == 6) {
                    total += seen3[sum9 % 3];
                } else if (d == 9) {
                    total += seen9[sum9];
                } else if (d == 7) {
                    total += seen7[weighted7];
                } else if (d == 4) {
                    total += 1;
                    if (i >= 1 && (10 * (s[i - 1] - '0') + d) % 4 == 0) total += i;
                } else {
                    total += 1;
                    if (i >= 1 && (10 * (s[i - 1] - '0') + d) % 8 == 0) total += 1;
                    if (i >= 2 && (100 * (s[i - 2] - '0') + 10 * (s[i - 1] - '0') + d) % 8 == 0) total += i - 1;
                }
            }
            seen3[sum9 % 3]++;
            seen9[sum9]++;
            seen7[weighted7]++;
        }
        return total;
    }
};
