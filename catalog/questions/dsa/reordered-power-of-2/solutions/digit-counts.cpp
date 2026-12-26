#include <array>
using namespace std;

class Solution {
public:
    bool reorderedPowerOf2(int n) {
        array<int, 10> wanted = digitCounts(n);
        for (int exponent = 0; exponent < 40; exponent++) {
            long long power = 1LL << exponent;
            array<int, 10> counts = digitCounts(power);
            if (counts == wanted) return true;
        }
        return false;
    }

private:
    array<int, 10> digitCounts(long long value) {
        array<int, 10> counts{};
        while (value > 0) {
            int digit = value % 10;
            counts[digit]++;
            value /= 10;
        }
        return counts;
    }
};
