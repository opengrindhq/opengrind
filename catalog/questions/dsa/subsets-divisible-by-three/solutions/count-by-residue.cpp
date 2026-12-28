#include <vector>
using namespace std;

class Solution {
public:
    long long countGroups(vector<int>& nums) {
        long long counts[3] = {0, 0, 0};
        for (int value : nums) {
            int remainder = value % 3;
            counts[remainder]++;
        }
        long long c0 = counts[0], c1 = counts[1], c2 = counts[2];
        // p for a pair, t for a triple. The digits are the remainders in it.
        long long p00 = c0 * (c0 - 1) / 2;
        long long p12 = c1 * c2;
        long long t000 = c0 * (c0 - 1) * (c0 - 2) / 6;
        long long t111 = c1 * (c1 - 1) * (c1 - 2) / 6;
        long long t222 = c2 * (c2 - 1) * (c2 - 2) / 6;
        long long t012 = c0 * c1 * c2;
        long long total = p00 + p12 + t000 + t111 + t222 + t012;
        return total;
    }
};
