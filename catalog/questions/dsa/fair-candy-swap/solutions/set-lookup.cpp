#include <vector>
#include <unordered_set>
using namespace std;

class Solution {
public:
    vector<int> fairCandySwap(vector<int>& aliceSizes, vector<int>& bobSizes) {
        long long aliceTotal = 0, bobTotal = 0;
        for (int size : aliceSizes) aliceTotal += size;
        for (int size : bobSizes) bobTotal += size;
        long long gap = aliceTotal - bobTotal;
        long long halfGap = gap / 2;
        unordered_set<long long> bobSet(bobSizes.begin(), bobSizes.end());
        for (int a : aliceSizes) {
            long long needed = a - halfGap;
            bool inBob = bobSet.count(needed) > 0;
            if (inBob) return {a, (int)needed};
        }
        return {};
    }
};
