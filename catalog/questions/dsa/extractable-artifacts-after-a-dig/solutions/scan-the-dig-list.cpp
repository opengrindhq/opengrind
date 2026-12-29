#include <vector>
using namespace std;

class Solution {
public:
    int digArtifacts(int n, vector<vector<int>>& artifacts, vector<vector<int>>& dig) {
        int count = 0;
        for (auto &a : artifacts) {
            bool whole = true;
            for (int r = a[0]; r <= a[2] && whole; r++) {
                for (int c = a[1]; c <= a[3] && whole; c++) {
                    bool found = false;
                    for (size_t j = 0; j < dig.size() && !found; j++)
                        if (dig[j][0] == r && dig[j][1] == c) found = true;
                    if (!found) whole = false;
                }
            }
            if (whole) count++;
        }
        return count;
    }
};
