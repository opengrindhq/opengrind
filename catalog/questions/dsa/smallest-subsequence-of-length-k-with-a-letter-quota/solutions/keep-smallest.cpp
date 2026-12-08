#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestSubsequence(string s, int k, char letter, int repetition) {
        int n = s.size();
        // later[i] counts the copies of letter from position i to the end.
        vector<int> later(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            later[i] = later[i + 1] + (s[i] == letter ? 1 : 0);
        }
        string kept;
        int keptLetters = 0;
        for (int i = 0; i < n; i++) {
            char c = s[i];
            while (!kept.empty() && kept.back() > c) {
                char top = kept.back();
                // Dropping the top must still leave room to reach length k.
                if ((int)kept.size() - 1 + (n - i) < k) break;
                // Dropping a copy of letter must still leave enough copies to meet the quota.
                if (top == letter && keptLetters - 1 + later[i] < repetition) break;
                if (top == letter) keptLetters--;
                kept.pop_back();
            }
            if ((int)kept.size() < k) {
                if (c == letter) {
                    kept.push_back(c);
                    keptLetters++;
                } else if (k - (int)kept.size() - 1 >= repetition - keptLetters) {
                    // Keep room for the copies of letter still owed.
                    kept.push_back(c);
                }
            }
        }
        return kept;
    }
};
