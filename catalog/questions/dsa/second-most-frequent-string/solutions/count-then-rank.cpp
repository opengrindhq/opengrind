#include <algorithm>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string secondMostFrequent(vector<string>& words) {
        unordered_map<string, int> counts;
        for (const string& word : words) counts[word]++;
        if (counts.size() < 2) return "";
        // The distinct words, highest count first.
        vector<pair<string, int>> ranked(counts.begin(), counts.end());
        sort(ranked.begin(), ranked.end(), [](const pair<string, int>& a, const pair<string, int>& b) { return a.second > b.second; });
        return ranked[1].first;
    }
};
