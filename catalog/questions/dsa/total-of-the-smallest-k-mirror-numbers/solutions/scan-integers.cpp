#include <vector>
using namespace std;

class Solution {
public:
    bool readsSameInBase(long long x, int base) {
        vector<int> digits;
        while (x > 0) {
            digits.push_back(x % base);
            x /= base;
        }
        return digits == vector<int>(digits.rbegin(), digits.rend());
    }

    long long kMirror(int k, int n) {
        long long total = 0;
        long long x = 0;
        for (int found = 1; found <= n; found++) {
            // Test every integer after the last one kept, in both bases.
            x++;
            while (!(readsSameInBase(x, 10) && readsSameInBase(x, k))) x++;
            total += x;
        }
        return total;
    }
};
