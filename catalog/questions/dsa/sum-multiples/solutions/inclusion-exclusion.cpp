#include <vector>
using namespace std;

class Solution {
public:
    int sumOfMultiples(int n) {
        // The multiples of k up to n are k, 2k, ... mk, where m is n / k. Their sum is k * (1 + ... + m).
        auto part = [n](int k) {
            int m = n / k;
            return k * m * (m + 1) / 2;
        };
        int singles = part(3) + part(5) + part(7);
        int pairs = part(15) + part(21) + part(35);  // numbers that two of the divisors share
        int triple = part(105);  // numbers that all three share
        return singles - pairs + triple;
    }
};
