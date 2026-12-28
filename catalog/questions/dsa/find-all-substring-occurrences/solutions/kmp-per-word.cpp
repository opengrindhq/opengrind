#include <string>
#include <vector>
using namespace std;

class Solution {
    // k letters of word match so far. Returns how many match once letter is read too.
    int growMatch(const string& word, const vector<int>& fail, int k, char letter) {
        while (k > 0 && letter != word[k]) k = fail[k - 1];
        if (letter == word[k]) k++;
        return k;
    }

    // table[i] is the length of the longest shorter prefix of word that also ends at letter i.
    vector<int> failTable(const string& word) {
        int m = word.size();
        vector<int> table(m, 0);
        int k = 0;
        for (int i = 1; i < m; i++) {
            k = growMatch(word, table, k, word[i]);
            table[i] = k;
        }
        return table;
    }

    vector<int> startsOf(const string& s, const string& word) {
        int m = word.size();
        vector<int> fail = failTable(word);
        vector<int> hits;
        int start = 0;  // where the word lies: the earliest start not ruled out yet
        for (int i = 0; i < (int)s.size(); i++) {
            int k = growMatch(word, fail, i - start, s[i]);
            int kept = k;
            if (k == m) {
                hits.push_back(start);
                kept = fail[k - 1];  // a match can begin inside the last one
            }
            start = i - kept + 1;
        }
        return hits;
    }

public:
    vector<vector<int>> findAllOccurrences(string s, vector<string>& words) {
        vector<vector<int>> result;
        for (const string& word : words) result.push_back(startsOf(s, word));
        return result;
    }
};
