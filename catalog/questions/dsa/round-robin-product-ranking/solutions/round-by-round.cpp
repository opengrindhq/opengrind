#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> roundRobinRanking(vector<vector<int>>& companies) {
        vector<vector<int>> lists(companies);
        int longest = 0;
        for (vector<int>& c : lists) {
            sort(c.begin(), c.end(), greater<int>());
            longest = max(longest, (int)c.size());
        }
        vector<int> out;
        for (int place = 0; place < longest; place++) {
            vector<int> thisRound;
            for (const vector<int>& c : lists) {
                if (place < (int)c.size()) thisRound.push_back(c[place]);
            }
            out.insert(out.end(), thisRound.begin(), thisRound.end());
        }
        return out;
    }
};
