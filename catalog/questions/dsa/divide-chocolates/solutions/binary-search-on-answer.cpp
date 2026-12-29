#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int divideChocolates(vector<int>& arr, int k) {
        auto countPieces = [&](int target) {
            int pieces = 0, run = 0;
            for (int x : arr) {
                int grown = run + x;
                if (grown >= target) {
                    pieces++;
                    run = 0;
                } else {
                    run = grown;
                }
            }
            return pieces;
        };
        int need = k + 1;
        int lo = *min_element(arr.begin(), arr.end());
        int hi = 0;
        for (int x : arr) hi += x;
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            int made = countPieces(mid);
            if (made >= need) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
