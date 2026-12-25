#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortByBits(vector<int>& arr) {
        vector<int> ranked = arr;
        sort(ranked.begin(), ranked.end(), [](int a, int b) {
            int onesA = __builtin_popcount(a), onesB = __builtin_popcount(b);
            if (onesA != onesB) return onesA < onesB;  // fewer 1 bits first
            return a < b;                              // on a tie, the smaller value first
        });
        return ranked;
    }
};
