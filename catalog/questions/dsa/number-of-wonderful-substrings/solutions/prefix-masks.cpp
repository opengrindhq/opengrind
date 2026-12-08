#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long wonderfulSubstrings(string word) {
        vector<long long> seen(1024, 0);
        seen[0] = 1;
        int mask = 0;
        long long total = 0;
        for (char ch : word) {
            mask ^= 1 << (ch - 'a');
            total += seen[mask];
            for (int bit = 0; bit < 10; bit++) {
                total += seen[mask ^ (1 << bit)];
            }
            seen[mask]++;
        }
        return total;
    }
};
