#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> sortEntries(vector<string>& entries) {
        vector<pair<int, string>> scored;
        scored.reserve(entries.size());
        for (const string& entry : entries) {
            scored.push_back({scoreOf(entry), entry});
        }
        stable_sort(scored.begin(), scored.end(),
                    [](const pair<int, string>& a, const pair<int, string>& b) { return a.first < b.first; });
        vector<string> out;
        out.reserve(scored.size());
        for (const auto& p : scored) out.push_back(p.second);
        return out;
    }

private:
    static int letterValue(char c) {
        switch (c) {
            case 'I': return 1;
            case 'V': return 5;
            case 'X': return 10;
            case 'L': return 50;
            case 'C': return 100;
            case 'D': return 500;
            case 'M': return 1000;
            default: return 0;
        }
    }

    static int scoreOf(const string& entry) {
        size_t space = entry.find(' ');
        int nameLength = (int)space;
        string numeral = entry.substr(space + 1);
        int total = 0;
        for (size_t i = 0; i < numeral.size(); i++) {
            int v = letterValue(numeral[i]);
            if (i + 1 < numeral.size() && v < letterValue(numeral[i + 1])) total -= v;
            else total += v;
        }
        return nameLength + total;
    }
};
