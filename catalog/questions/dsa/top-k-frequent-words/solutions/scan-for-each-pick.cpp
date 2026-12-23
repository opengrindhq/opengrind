#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> topKFrequent(vector<string>& words, int k) {
        unordered_map<string, int> counts;
        for (const string& word : words) counts[word]++;
        vector<string> chosen;
        unordered_set<string> taken;
        for (int i = 0; i < k; i++) {
            string best;  // empty until this round has seen a word
            for (const auto& [word, count] : counts) {
                if (taken.count(word)) continue;
                if (best.empty() || count > counts[best] || (count == counts[best] && word < best)) best = word;
            }
            chosen.push_back(best);
            taken.insert(best);
        }
        return chosen;
    }
};
