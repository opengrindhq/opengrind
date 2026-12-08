#include <bitset>
using namespace std;

class Solution {
public:
    int minChanges(int n, int k) {
        // Every 1 bit of k must already be a 1 bit of n, since a change can only turn a bit off.
        if ((n & k) != k) {
            return -1;
        }
        return (int)bitset<32>(n ^ k).count();
    }
};
