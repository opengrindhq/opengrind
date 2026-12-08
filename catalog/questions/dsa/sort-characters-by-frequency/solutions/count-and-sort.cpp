#include <algorithm>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string frequencySort(string s) {
        unordered_map<char, int> counts;
        for (char c : s) {
            counts[c]++;
        }
        vector<pair<char, int>> blocks(counts.begin(), counts.end());
        // Most copies first; each character is written out as one block.
        sort(blocks.begin(), blocks.end(),
             [](const pair<char, int>& a, const pair<char, int>& b) { return a.second > b.second; });
        string out;
        out.reserve(s.size());
        for (const auto& block : blocks) {
            out.append(block.second, block.first);
        }
        return out;
    }
};
