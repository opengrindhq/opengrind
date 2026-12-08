#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestCompletingWord(string licensePlate, vector<string>& words) {
        vector<int> need(26, 0);
        for (char ch : licensePlate) {
            char c = tolower(ch);
            if (c >= 'a' && c <= 'z') {
                need[c - 'a']++;
            }
        }
        string best;
        bool found = false;
        for (const string& word : words) {
            // Only a strictly shorter word can replace the answer, so the first word of each length wins.
            if (found && word.size() >= best.size()) {
                continue;
            }
            vector<int> have(26, 0);
            for (char ch : word) {
                have[ch - 'a']++;
            }
            bool ok = true;
            for (int i = 0; i < 26; i++) {
                if (have[i] < need[i]) {
                    ok = false;
                    break;
                }
            }
            if (ok) {
                best = word;
                found = true;
            }
        }
        return best;
    }
};
