#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countGoodIntegers(string num1, string num2, int minSum, int maxSum) {
        const long long MOD = 1000000007LL;
        int top = max((int)num1.size(), (int)num2.size());
        int maxDigitSum = 9 * top;
        vector<vector<long long>> ways(top + 1, vector<long long>(maxDigitSum + 1, 0));
        ways[0][0] = 1;
        for (int k = 1; k <= top; k++)
            for (int s = 0; s <= maxDigitSum; s++)
                for (int d = 0; d <= 9 && d <= s; d++)
                    ways[k][s] = (ways[k][s] + ways[k - 1][s - d]) % MOD;

        auto countUpTo = [&](const string& x) {
            long long total = 0;
            int prefix = 0, length = x.size();
            for (int i = 0; i < length; i++) {
                int digit = x[i] - '0';
                int rest = length - i - 1;
                for (int d = 0; d < digit; d++) {
                    int base = prefix + d;
                    int lo = max(0, minSum - base);
                    int hi = min(maxSum - base, maxDigitSum);
                    long long found = 0;
                    for (int t = lo; t <= hi; t++) found = (found + ways[rest][t]) % MOD;
                    total = (total + found) % MOD;
                }
                prefix += digit;
            }
            long long found = prefix >= minSum && prefix <= maxSum ? 1 : 0;
            return (total + found) % MOD;
        };

        long long upToHigh = countUpTo(num2);
        long long upToLow = countUpTo(num1);
        int digitSum1 = 0;
        for (char c : num1) digitSum1 += c - '0';
        long long lowItself = (digitSum1 >= minSum && digitSum1 <= maxSum) ? 1 : 0;
        long long answer = (upToHigh - upToLow + lowItself) % MOD;
        if (answer < 0) answer += MOD;
        return (int)answer;
    }
};
