#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestCompletingWord(string licensePlate, vector<string>& words) {
        vector<int> need(26, 0);  // how many of each letter the plate has
        for (char ch : licensePlate) {
            char letter = tolower(ch);
            if (letter >= 'a' && letter <= 'z') {
                need[letter - 'a']++;
            }
        }
        string best;  // empty until a word completes the plate; no word is empty
        for (const string& word : words) {
            // Only a strictly shorter word can replace the best, so the first word of each length wins.
            bool shorter = best.empty() || word.size() < best.size();
            if (!shorter) {
                continue;
            }
            vector<int> have(26, 0);  // how many of each letter this word has
            for (char letter : word) {
                have[letter - 'a']++;
            }
            bool completes = true;
            for (int i = 0; i < 26; i++) {
                if (have[i] < need[i]) {
                    completes = false;
                    break;
                }
            }
            if (completes) {
                best = word;
            }
        }
        return best;
    }
};
