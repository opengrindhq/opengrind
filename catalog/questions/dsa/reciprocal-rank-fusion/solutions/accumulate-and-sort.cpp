#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> fuseRankings(vector<vector<string>>& rankings, int k) {
        unordered_map<string, double> scores;
        for (auto& ranking : rankings) {
            int rank = 0;
            for (auto& doc : ranking) {
                rank++;
                double weight = 1.0 / (k + rank);
                double before = scores[doc];  // 0 for a new document
                scores[doc] = before + weight;
            }
        }
        vector<string> ranked;
        for (auto& entry : scores) ranked.push_back(entry.first);
        sort(ranked.begin(), ranked.end(), [&](const string& a, const string& b) {
            if (scores[a] != scores[b]) return scores[a] > scores[b];
            return a < b;
        });
        return ranked;
    }
};
