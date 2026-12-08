#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int digArtifacts(int n, vector<vector<int>>& artifacts, vector<vector<int>>& dig) {
        set<int> dug;
        for (auto &d : dig) dug.insert(d[0] * n + d[1]);
        int count = 0;
        for (auto &a : artifacts) {
            bool all = true;
            for (int r = a[0]; r <= a[2] && all; r++)
                for (int c = a[1]; c <= a[3] && all; c++)
                    if (!dug.count(r * n + c)) all = false;
            if (all) count++;
        }
        return count;
    }
};
