#include <vector>
using namespace std;

class Solution {
public:
    vector<int> fairCandySwap(vector<int>& aliceSizes, vector<int>& bobSizes) {
        long long aliceTotal = 0, bobTotal = 0;
        for (int size : aliceSizes) aliceTotal += size;
        for (int size : bobSizes) bobTotal += size;
        long long gap = aliceTotal - bobTotal;
        for (int a : aliceSizes) {
            for (int b : bobSizes) {
                // Alice loses a - b and Bob gains it, so the gap closes by twice that.
                long long moved = a - b;
                long long closes = 2 * moved;
                if (closes == gap) return {a, b};
            }
        }
        return {};
    }
};
