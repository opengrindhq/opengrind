#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> moveMarbles(vector<int>& positions, vector<int>& sources, vector<int>& targets) {
        unordered_set<int> occupied(positions.begin(), positions.end());
        for (size_t i = 0; i < sources.size(); i++) {
            int src = sources[i], dst = targets[i];
            occupied.erase(src);
            occupied.insert(dst);
        }
        vector<int> result(occupied.begin(), occupied.end());
        sort(result.begin(), result.end());
        return result;
    }
};
