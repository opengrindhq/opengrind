#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<vector<int>> removeInterval(vector<vector<int>>& intervals, vector<int>& toBeRemoved) {
        int ra = toBeRemoved[0], rb = toBeRemoved[1];
        vector<vector<int>> result;
        for (auto& iv : intervals) {
            int a = iv[0], b = iv[1];
            if (a < ra) result.push_back({a, min(b, ra)});
            if (rb < b) result.push_back({max(a, rb), b});
        }
        return result;
    }
};
