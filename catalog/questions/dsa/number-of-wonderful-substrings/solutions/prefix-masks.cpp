#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long wonderfulSubstrings(string word) {
        vector<int> seen(1024, 0);  // how many times each running set of odd letters came up
        seen[0] = 1;  // the empty start, before the first letter
        int mask = 0;  // one bit per letter: 1 when its count so far is odd
        long long total = 0;
        for (char ch : word) {
            mask ^= 1 << (ch - 'a');
            int same = seen[mask];  // starts that leave no odd letter
            int one_apart = 0;  // starts that leave exactly one odd letter
            for (int bit = 0; bit < 10; bit++) {
                one_apart += seen[mask ^ (1 << bit)];
            }
            total += same + one_apart;
            seen[mask]++;
        }
        return total;
    }
};
