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
        for (char ch : s) {
            counts[ch]++;
        }
        // Most copies first; each character is written out as one block.
        vector<pair<char, int>> blocks(counts.begin(), counts.end());
        sort(blocks.begin(), blocks.end(),
             [](const pair<char, int>& a, const pair<char, int>& b) { return a.second > b.second; });
        string out;
        out.reserve(s.size());
        for (const auto& [ch, copies] : blocks) {
            out.append(copies, ch);
        }
        return out;
    }
};
