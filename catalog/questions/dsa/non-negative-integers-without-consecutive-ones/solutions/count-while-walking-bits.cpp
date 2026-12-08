#include <vector>
using namespace std;

class Solution {
public:
    int findIntegers(int n) {
        int length = 0;
        for (int x = n; x > 0; x >>= 1) length++;
        // ways[k]: binary strings of length k with no two 1s side by side.
        vector<int> ways = {1, 2};
        while ((int)ways.size() <= length) {
            ways.push_back(ways[ways.size() - 1] + ways[ways.size() - 2]);
        }
        int total = 0;
        for (int index = 0; index < length; index++) {
            int shift = length - index - 1;
            if ((n >> shift) & 1) {
                // Put a 0 here. The bits below it are free, as long as they have no two 1s side by side.
                total += ways[shift];
                // Matching this 1 would need the previous bit of n to be 0, so the walk ends here.
                if (index > 0 && ((n >> (shift + 1)) & 1)) return total;
            }
        }
        // Every bit of n was matched without a clash, so n itself qualifies.
        return total + 1;
    }
};
