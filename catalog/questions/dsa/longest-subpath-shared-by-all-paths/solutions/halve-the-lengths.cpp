#include <algorithm>
#include <iterator>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCommonSubpath(int n, vector<vector<int>>& paths) {
        int shortest = (int)paths[0].size();
        for (auto& p : paths) shortest = min(shortest, (int)p.size());
        int lo = 0, hi = shortest;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            set<vector<int>> common;
            for (size_t k = 0; k < paths.size(); k++) {
                const vector<int>& path = paths[k];
                set<vector<int>> runs;
                for (int i = 0; i + mid <= (int)path.size(); i++) {
                    runs.insert(vector<int>(path.begin() + i, path.begin() + i + mid));
                }
                if (k == 0) {
                    common = runs;
                } else {
                    set<vector<int>> both;
                    set_intersection(common.begin(), common.end(), runs.begin(), runs.end(), inserter(both, both.begin()));
                    common = both;
                }
            }
            if (!common.empty()) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
