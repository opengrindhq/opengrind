#include <string>
using namespace std;

class Solution {
public:
    string sumPalindromes(int n) {
        int half = (n + 1) / 2;
        int lowest = n == 1 ? 0 : 1;
        long long combos = 10 - lowest;
        for (int k = 1; k < half; k++) combos *= 10;
        long long total = 0;
        for (int i = 0; i < half; i++) {
            long long perDigit = i == 0 ? combos / (10 - lowest) : combos / 10;
            long long digitTotal = 45 * perDigit; // 0 + 1 + ... + 9 = 45
            int j = n - 1 - i;
            long long leftPlace = tenPow(j), rightPlace = tenPow(i);
            long long weight = i == j ? leftPlace : leftPlace + rightPlace;
            long long added = digitTotal * weight;
            total += added;
        }
        return to_string(total);
    }

private:
    long long tenPow(int e) {
        long long r = 1;
        for (int k = 0; k < e; k++) r *= 10;
        return r;
    }
};
