#include <string>
using namespace std;

class Solution {
public:
    int countGoodIntegers(string num1, string num2, int minSum, int maxSum) {
        const int MOD = 1000000007;
        // A bound can pass the 64-bit limit, so the numbers are held in 128 bits.
        __int128 low = 0, high = 0;
        for (char c : num1) low = low * 10 + (c - '0');
        for (char c : num2) high = high * 10 + (c - '0');

        int count = 0;
        for (__int128 number = low; number <= high; number++) {
            int digitSum = 0;
            __int128 rest = number;
            while (rest > 0) {
                digitSum += (int)(rest % 10);
                rest /= 10;
            }
            if (digitSum >= minSum && digitSum <= maxSum) count = (count + 1) % MOD;
        }
        return count;
    }
};
