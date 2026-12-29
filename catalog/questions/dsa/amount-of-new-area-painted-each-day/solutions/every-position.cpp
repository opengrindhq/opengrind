#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> paintNewArea(vector<vector<int>>& intervals) {
        unordered_set<int> painted;
        vector<int> result;
        for (auto& interval : intervals) {
            int start = interval[0], end = interval[1];
            vector<int> fresh;
            for (int x = start; x < end; x++) {
                if (!painted.count(x)) fresh.push_back(x);
            }
            painted.insert(fresh.begin(), fresh.end());
            result.push_back(fresh.size());
        }
        return result;
    }
};
