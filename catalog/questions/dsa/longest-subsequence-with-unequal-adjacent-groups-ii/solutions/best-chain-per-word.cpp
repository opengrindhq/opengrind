#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> getWordsInLongestSubsequence(vector<string>& words, vector<int>& groups) {
        int n = words.size();
        // best[i] is the length of the longest valid chain that ends at word i.
        // prev[i] is the position of the word just before it in that chain, or -1.
        vector<int> best(n, 1), prev(n, -1);
        int end = 0, endBest = 0;
        for (int i = 0; i < n; i++) {
            // Of the earlier words that may come right before word i, find the one with the longest chain.
            int before = -1, beforeBest = 0;
            for (int j = 0; j < i; j++) {
                if (groups[j] != groups[i] && oneLetterApart(words[j], words[i])) {
                    if (best[j] > beforeBest) {
                        before = j;
                        beforeBest = best[j];
                    }
                }
            }
            best[i] = beforeBest + 1;
            prev[i] = before;
            if (best[i] > endBest) {
                end = i;
                endBest = best[i];
            }
        }
        // Walk back from the end of the longest chain.
        vector<string> picked;
        for (int at = end; at != -1; at = prev[at]) {
            picked.push_back(words[at]);
        }
        reverse(picked.begin(), picked.end());
        return picked;
    }

private:
    static bool oneLetterApart(const string& a, const string& b) {
        if (a.size() != b.size()) return false;
        int diff = 0;
        for (size_t k = 0; k < a.size(); k++) {
            if (a[k] != b[k]) {
                diff++;
                if (diff > 1) return false;
            }
        }
        return diff == 1;
    }
};
