#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestMissingSequence(vector<int>& rolls, int k) {
        vector<char> seen(k + 1, 0);
        int distinct = 0;
        int pieces = 0;
        for (int r : rolls) {
            if (!seen[r]) {
                seen[r] = 1;
                distinct++;
            }
            if (distinct == k) {
                pieces++;
                fill(seen.begin(), seen.end(), 0);
                distinct = 0;
            }
        }
        return pieces + 1;
    }
};
