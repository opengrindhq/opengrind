#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int findTheLongestBalancedSubstring(string s) {
        vector<pair<char, int>> runs;  // the blocks of equal characters, each with its length
        for (char ch : s) {
            if (!runs.empty() && runs.back().first == ch) runs.back().second++;
            else runs.push_back({ch, 1});
        }
        int best = 0;
        for (size_t i = 0; i + 1 < runs.size(); i++) {
            auto [leftCh, leftLen] = runs[i];
            auto [rightCh, rightLen] = runs[i + 1];
            if (leftCh == '0' && rightCh == '1') {
                int shorter = min(leftLen, rightLen);
                best = max(best, 2 * shorter);
            }
        }
        return best;
    }
};
