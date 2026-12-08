#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSpecialSum(vector<int>& arr) {
        int total = 0;
        for (int x : arr) total += x;
        int prefix = 0;
        int best = INT_MAX;
        for (int x : arr) {
            prefix += x;
            best = min(best, prefix + (total - (prefix - x)));
        }
        return best;
    }
};
