#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string findLongestWord(string s, vector<string>& dictionary) {
        string best = "";
        for (const string& word : dictionary) {
            // A table of common subsequence lengths between s and the word.
            vector<int> prev(word.size() + 1, 0);
            for (char letter : s) {
                vector<int> cur(word.size() + 1, 0);
                for (size_t j = 1; j <= word.size(); j++) {
                    char target = word[j - 1];
                    if (letter == target) {
                        cur[j] = prev[j - 1] + 1;
                    } else {
                        cur[j] = max(prev[j], cur[j - 1]);
                    }
                }
                prev = cur;
            }
            bool made = prev[word.size()] == (int)word.size();
            if (made && (word.size() > best.size() || (word.size() == best.size() && word < best))) best = word;
        }
        return best;
    }
};
