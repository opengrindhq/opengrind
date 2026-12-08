#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int findTheLongestBalancedSubstring(string s) {
        vector<pair<char, int>> runs;
        for (char ch : s) {
            if (!runs.empty() && runs.back().first == ch) runs.back().second++;
            else runs.push_back({ch, 1});
        }
        int best = 0;
        for (size_t i = 0; i + 1 < runs.size(); i++) {
            if (runs[i].first == '0' && runs[i + 1].first == '1')
                best = max(best, 2 * min(runs[i].second, runs[i + 1].second));
        }
        return best;
    }
};
