#include <vector>
using namespace std;

class Solution {
public:
    vector<int> bitOperations(int n, int i) {
        int mask = 1 << i;
        int kept = n & mask;
        int withSet = n | mask;
        int cleared = n & ~mask;
        int flipped = n ^ mask;

        int count = 0;
        int current = n;
        while (current > 0) {
            count++;
            int below = current - 1;
            int rest = current & below;
            current = rest;
        }

        return {kept != 0 ? 1 : 0, withSet, cleared, flipped, count};
    }
};
