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
        int largestId = (int)distinct.size() - 1;
        while (true) {
            map<long long, int> counts, first;
            for (int start = 0; start + 1 < (int)tokens.size(); start++) {
                long long pair = (long long)tokens[start] * 1000000LL + tokens[start + 1];
                counts[pair]++;
                if (!first.count(pair)) first[pair] = start;
            }
            if (counts.empty()) break;
            int best = 0;
            for (auto& kv : counts) best = max(best, kv.second);
            if (best < threshold) break;
            long long bestPair = -1;
            int bestFirst = INT_MAX;
            for (auto& kv : counts) {
                if (kv.second == best && first[kv.first] < bestFirst) {
                    bestFirst = first[kv.first];
                    bestPair = kv.first;
                }
            }
            int a = (int)(bestPair / 1000000LL);
            int b = (int)(bestPair % 1000000LL);
            largestId++;
            vector<int> merged;
            size_t i = 0;
            while (i < tokens.size()) {
                if (i + 1 < tokens.size() && tokens[i] == a && tokens[i + 1] == b) {
                    merged.push_back(largestId);
                    i += 2;
                } else {
                    merged.push_back(tokens[i]);
                    i++;
                }
            }
            tokens = merged;
        }
        return tokens;
    }
};
