#include <vector>
#include <unordered_set>
using namespace std;

class Solution {
public:
    vector<int> fairCandySwap(vector<int>& aliceSizes, vector<int>& bobSizes) {
        long long sumA = 0, sumB = 0;
        for (int x : aliceSizes) sumA += x;
        for (int y : bobSizes) sumB += y;
        long long halfGap = (sumA - sumB) / 2;
        unordered_set<long long> bobSet(bobSizes.begin(), bobSizes.end());
        for (int a : aliceSizes) {
            long long b = a - halfGap;
            if (bobSet.count(b)) return {a, (int)b};
        }
        return {};
    }
};
