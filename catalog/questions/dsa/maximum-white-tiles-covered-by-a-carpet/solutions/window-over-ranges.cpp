#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumWhiteTiles(vector<vector<int>>& tiles, int carpetLen) {
        vector<vector<int>> sorted = tiles;
        sort(sorted.begin(), sorted.end());
        int n = sorted.size();
        vector<long long> whole(n + 1, 0);
        for (int k = 0; k < n; k++) {
            whole[k + 1] = whole[k] + sorted[k][1] - sorted[k][0] + 1;
        }
        long long best = 0;
        int reach = 0;
        for (int i = 0; i < n; i++) {
            long long start = sorted[i][0];
            long long end = start + carpetLen - 1;
            reach = max(reach, i);
            while (reach < n && sorted[reach][1] <= end) reach++;
            long long full = whole[reach] - whole[i]; // white tiles in the ranges covered from end to end
            long long part = 0; // white tiles reached in the next range
            if (reach < n && sorted[reach][0] <= end) part = end - sorted[reach][0] + 1;
            long long covered = full + part;
            best = max(best, covered);
        }
        return (int)best;
    }
};
