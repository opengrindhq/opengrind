#include <array>
using namespace std;

class Solution {
public:
    bool reorderedPowerOf2(int n) {
        array<int, 10> wanted = digitCounts(n);
        for (int exponent = 0; exponent < 40; exponent++) {
            if (digitCounts(1LL << exponent) == wanted) return true;
        }
        return false;
    }

private:
    array<int, 10> digitCounts(long long value) {
        array<int, 10> counts{};
        while (value > 0) {
            counts[value % 10]++;
            value /= 10;
        }
        return counts;
    }
};
