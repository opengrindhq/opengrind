#include <vector>
using namespace std;

class Solution {
public:
    int countTriplets(vector<int>& nums) {
        const int bits = 16;
        const int size = 1 << bits;
        // supersets[m] ends up as how many values contain every bit of the mask m.
        vector<long long> supersets(size, 0);
        for (int x : nums) supersets[x]++;
        for (int bit = 0; bit < bits; bit++) {
            for (int mask = 0; mask < size; mask++) {
                if (!((mask >> bit) & 1)) supersets[mask] += supersets[mask | (1 << bit)];
            }
        }
        long long total = 0;
        for (int mask = 0; mask < size; mask++) {
            long long c = supersets[mask];
            long long term = c * c * c;
            total += (__builtin_popcount(mask) % 2) ? -term : term;
        }
        return (int)total;
    }
};
