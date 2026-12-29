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
        int best = 0;
        for (int target = lo; target <= hi; target++) {
            int made = countPieces(target);
            if (made < need) break;
            best = target;
        }
        return best;
    }
};
