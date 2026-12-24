#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    bool possibleBipartition(int n, vector<vector<int>>& dislikes) {
        // 2000 people make more splits than any number type here can count. Past its limit a double is infinity.
        double splits = pow(2.0, n);
        // Bit i of the mask says which group person i + 1 is in. Try every split.
        for (unsigned long long mask = 0; mask < splits; mask++) {
            // People are numbered from 1, so place 0 is not used.
            vector<int> group(n + 1, 0);
            for (int i = 0; i < n && i < 64; i++) {
                group[i + 1] = (mask >> i) & 1;
            }
            // The first dislike with both people in one group, if there is one.
            vector<int> clash;
            for (const auto& pair : dislikes) {
                if (group[pair[0]] == group[pair[1]]) {
                    clash = pair;
                    break;
                }
            }
            if (clash.empty()) {
                return true;
            }
        }
        return false;
    }
};
