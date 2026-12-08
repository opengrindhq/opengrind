#include <vector>
using namespace std;

class Solution {
public:
    int maxXorSubset(vector<int>& arr) {
        int basis[31] = {0};
        for (int x : arr) {
            for (int bit = 30; bit >= 0; bit--) {
                if (!((x >> bit) & 1)) continue;
                if (basis[bit] == 0) {
                    basis[bit] = x;
                    break;
                }
                x ^= basis[bit];
            }
        }
        int best = 0;
        for (int bit = 30; bit >= 0; bit--) {
            if (basis[bit] != 0 && (best ^ basis[bit]) > best) best ^= basis[bit];
        }
        return best;
    }
};
