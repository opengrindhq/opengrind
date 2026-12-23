#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    void build(const vector<int>& ordered, int start, vector<int>& path, vector<vector<int>>& out) {
        out.push_back(path);
        for (int i = start; i < (int)ordered.size(); i++) {
            // Equal values are next to each other. A repeat that is not the first choice here would start the same subset again.
            if (i > start && ordered[i] == ordered[i - 1]) continue;
            path.push_back(ordered[i]);
            build(ordered, i + 1, path, out);
            path.pop_back();
        }
    }

public:
    vector<vector<int>> subsetsWithDup(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        vector<vector<int>> out;
        vector<int> path;
        build(ordered, 0, path, out);
        return out;
    }
};
