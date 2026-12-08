#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> fuseRankings(vector<vector<string>>& rankings, int k) {
        unordered_map<string, double> scores;
        for (auto& ranking : rankings)
            for (int i = 0; i < (int)ranking.size(); i++)
                scores[ranking[i]] += 1.0 / (k + i + 1);
        vector<string> docs;
        for (auto& entry : scores) docs.push_back(entry.first);
        sort(docs.begin(), docs.end(), [&](const string& a, const string& b) {
            if (scores[a] != scores[b]) return scores[a] > scores[b];
            return a < b;
        });
        return docs;
    }
};
