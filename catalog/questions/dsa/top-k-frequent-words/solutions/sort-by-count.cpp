#include <algorithm>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> topKFrequent(vector<string>& words, int k) {
        unordered_map<string, int> counts;
        for (const string& word : words) counts[word]++;
        vector<pair<string, int>> ranked(counts.begin(), counts.end());
        // Higher count first, then alphabetical order.
        sort(ranked.begin(), ranked.end(), [](const pair<string, int>& a, const pair<string, int>& b) {
            if (a.second != b.second) return a.second > b.second;
            return a.first < b.first;
        });
        vector<string> chosen;
        for (int i = 0; i < k; i++) chosen.push_back(ranked[i].first);
        return chosen;
    }
};
