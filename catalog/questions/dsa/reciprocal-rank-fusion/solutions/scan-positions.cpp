#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> fuseRankings(vector<vector<string>>& rankings, int k) {
        vector<string> docs;
        unordered_set<string> met;
        for (auto& ranking : rankings)
            for (auto& doc : ranking)
                if (met.insert(doc).second) docs.push_back(doc);
        unordered_map<string, double> scores;
        for (auto& doc : docs) {
            double total = 0.0;
            for (auto& ranking : rankings) {
                double weight = 0.0;  // a document missing from this list adds nothing
                auto place = find(ranking.begin(), ranking.end(), doc);
                if (place != ranking.end()) {
                    int rank = (int)(place - ranking.begin()) + 1;
                    weight = 1.0 / (k + rank);
                }
                total += weight;
            }
            scores[doc] = total;
        }
        vector<string> ranked = docs;
        sort(ranked.begin(), ranked.end(), [&](const string& a, const string& b) {
            if (scores[a] != scores[b]) return scores[a] > scores[b];
            return a < b;
        });
        return ranked;
    }
};
