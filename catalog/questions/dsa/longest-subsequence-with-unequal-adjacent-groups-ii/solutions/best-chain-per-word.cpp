#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> getWordsInLongestSubsequence(vector<string>& words, vector<int>& groups) {
        // best[i] is the length of the longest valid chain that ends at word i. before[i] is the word just before it.
        int n = words.size();
        vector<int> best(n, 1), before(n, -1);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                if (best[j] + 1 > best[i] && groups[j] != groups[i] && oneLetterApart(words[j], words[i])) {
                    best[i] = best[j] + 1;
                    before[i] = j;
                }
            }
        }
        int end = 0;
        for (int i = 1; i < n; i++) {
            if (best[i] > best[end]) end = i;
        }
        vector<string> picked;
        for (int at = end; at != -1; at = before[at]) picked.push_back(words[at]);
        reverse(picked.begin(), picked.end());
        return picked;
    }

private:
    static bool oneLetterApart(const string& a, const string& b) {
        if (a.size() != b.size()) return false;
        int diff = 0;
        for (size_t k = 0; k < a.size(); k++) {
            if (a[k] != b[k] && ++diff > 1) return false;
        }
        return diff == 1;
    }
};
