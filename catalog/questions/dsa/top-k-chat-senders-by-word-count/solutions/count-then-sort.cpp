#include <algorithm>
#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> topKSenders(vector<string>& senders, vector<string>& texts, int k) {
        map<string, int> totals;
        for (size_t i = 0; i < senders.size(); i++) {
            int words = 0;
            bool inWord = false;
            for (char c : texts[i]) {
                if (c == ' ') {
                    inWord = false;
                } else if (!inWord) {
                    inWord = true;
                    words++;
                }
            }
            totals[senders[i]] += words;
        }
        vector<pair<string, int>> ranked(totals.begin(), totals.end());
        sort(ranked.begin(), ranked.end(), [](const pair<string, int>& a, const pair<string, int>& b) {
            if (a.second != b.second) return a.second > b.second;
            return a.first < b.first;
        });
        vector<string> out;
        for (size_t i = 0; i < ranked.size() && (int)i < k; i++) out.push_back(ranked[i].first);
        return out;
    }
};
