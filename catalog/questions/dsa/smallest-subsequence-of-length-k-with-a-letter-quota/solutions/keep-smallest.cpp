#include <string>
#include <vector>
using namespace std;

class Solution {
    // later[i] counts the copies of letter from position i to the end.
    vector<int> countLater(const string& s, char letter) {
        int n = s.size();
        vector<int> later(n + 1, 0);
        for (int j = n - 1; j >= 0; j--) {
            later[j] = later[j + 1] + (s[j] == letter ? 1 : 0);
        }
        return later;
    }

public:
    string smallestSubsequence(string s, int k, char letter, int repetition) {
        int n = s.size();
        vector<int> later = countLater(s, letter);
        string kept;
        int keptLetters = 0;
        for (int i = 0; i < n; i++) {
            char c = s[i];
            int rest = n - i;      // characters still to read, this one included
            int ahead = later[i];  // copies of letter among them
            while (!kept.empty() && kept.back() > c) {
                char top = kept.back();
                int below = (int)kept.size() - 1;
                int longest = below + rest;  // the longest string we could still build without the top
                if (longest < k) break;
                if (top == letter) {
                    int others = keptLetters - 1;
                    int copies = others + ahead;  // the most copies we could still have without the top
                    if (copies < repetition) break;
                    keptLetters = others;
                }
                kept.pop_back();
            }
            if ((int)kept.size() < k) {
                int owed = repetition - keptLetters;  // copies the quota still needs
                int free = k - (int)kept.size() - 1;  // places left once this character joins
                if (c == letter) {
                    kept.push_back(c);
                    keptLetters++;
                } else if (free >= owed) {
                    kept.push_back(c);
                }
            }
        }
        return kept;
    }
};
