#include <cstdint>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestRepunitDivByK(int k) {
        // C++ has no built-in big number, so n is kept in parts of nine digits, lowest part first.
        const uint64_t PART = 1000000000;
        vector<uint32_t> n;
        for (int length = 1; length <= k; length++) {
            // n = n * 10 + 1, carrying from each part into the next.
            uint64_t carry = 1;
            for (uint32_t& part : n) {
                uint64_t value = part * 10ULL + carry;
                part = (uint32_t)(value % PART);
                carry = value / PART;
            }
            if (carry > 0) n.push_back((uint32_t)carry);
            // Long division of the whole number by k, from the highest part down.
            uint64_t rest = 0;
            for (int i = (int)n.size() - 1; i >= 0; i--) {
                rest = (rest * PART + n[i]) % k;
            }
            if (rest == 0) return length;
        }
        return -1;
    }
};
