#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxActiveSectionsAfterTrade(string s, vector<vector<int>>& queries) {
        int total = 0;
        for (char c : s) {
            if (c == '1') total++;
        }
        vector<int> answers;
        for (const vector<int>& q : queries) {
            int l = q[0], r = q[1];
            string t = "1" + s.substr(l, r - l + 1) + "1";
            vector<pair<char, int>> blocks;  // (character, length) of each block of t
            int i = 0;
            while (i < (int)t.size()) {
                int j = i;
                while (j + 1 < (int)t.size() && t[j + 1] == t[i]) j++;
                blocks.push_back({t[i], j - i + 1});
                i = j + 1;
            }
            int gain = 0;
            // Blocks alternate, so a block of ones in the middle has zeros on both sides.
            for (int k = 1; k + 1 < (int)blocks.size(); k++) {
                if (blocks[k].first == '1') {
                    int left = blocks[k - 1].second;
                    int right = blocks[k + 1].second;
                    gain = max(gain, left + right);
                }
            }
            answers.push_back(total + gain);
        }
        return answers;
    }
};
