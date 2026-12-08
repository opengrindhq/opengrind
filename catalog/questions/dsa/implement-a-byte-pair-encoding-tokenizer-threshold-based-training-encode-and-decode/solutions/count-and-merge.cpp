#include <climits>
#include <map>
#include <set>
#include <string>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> bpeEncode(string text, int threshold) {
        set<char> distinct(text.begin(), text.end());
        map<char, int> ids;
        for (char c : distinct) ids[c] = ids.size();
        vector<int> tokens;
        for (char c : text) tokens.push_back(ids[c]);
        int nextId = distinct.size();
        while (true) {
            map<long long, int> counts, first;
            for (int i = 0; i + 1 < (int)tokens.size(); i++) {
                long long key = (long long)tokens[i] * 1000000LL + tokens[i + 1];
                counts[key]++;
                if (!first.count(key)) first[key] = i;
            }
            if (counts.empty()) break;
            int best = 0;
            for (auto& kv : counts) best = max(best, kv.second);
            if (best < threshold) break;
            long long bestKey = -1;
            int bestFirst = INT_MAX;
            for (auto& kv : counts) {
                if (kv.second == best && first[kv.first] < bestFirst) {
                    bestFirst = first[kv.first];
                    bestKey = kv.first;
                }
            }
            int a = (int)(bestKey / 1000000LL);
            int b = (int)(bestKey % 1000000LL);
            vector<int> merged;
            size_t i = 0;
            while (i < tokens.size()) {
                if (i + 1 < tokens.size() && tokens[i] == a && tokens[i + 1] == b) {
                    merged.push_back(nextId);
                    i += 2;
                } else {
                    merged.push_back(tokens[i]);
                    i++;
                }
            }
            tokens = merged;
            nextId++;
        }
        return tokens;
    }
};
