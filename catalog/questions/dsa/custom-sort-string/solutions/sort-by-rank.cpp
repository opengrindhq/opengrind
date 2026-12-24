#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string customSortString(string order, string s) {
        int last = order.size();
        vector<int> rank(26, last);
        for (int i = 0; i < last; i++) rank[order[i] - 'a'] = i;
        vector<pair<int, char>> ranked;
        for (char ch : s) {
            // A letter that order never mentions ranks after every letter it does.
            int r = rank[ch - 'a'];
            ranked.push_back({r, ch});
        }
        vector<pair<int, char>> byRank = ranked;
        stable_sort(byRank.begin(), byRank.end(),
                    [](const pair<int, char>& a, const pair<int, char>& b) { return a.first < b.first; });
        string out;
        for (const auto& pair : byRank) out += pair.second;
        return out;
    }
};
