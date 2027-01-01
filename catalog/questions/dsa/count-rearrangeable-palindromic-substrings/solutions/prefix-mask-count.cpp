#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int countRearrangeable(string text) {
        unordered_map<int, int> counts;  // how many times each set of odd letters came up
        counts[0] = 1;  // the empty start, before the first letter
        int mask = 0;  // one bit per letter: 1 when its count so far is odd
        int total = 0;
        for (char ch : text) {
            mask ^= 1 << (ch - 'a');
            int same = counts[mask];  // starts that leave no odd letter
            int one_apart = 0;  // starts that leave exactly one odd letter
            for (int bit = 0; bit < 26; bit++) {
                auto found = counts.find(mask ^ (1 << bit));
                if (found != counts.end()) one_apart += found->second;
            }
            total += same + one_apart;
            counts[mask] = same + 1;
        }
        return total;
    }
};
