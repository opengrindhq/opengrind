#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScoreWords(vector<string>& words, vector<char>& letters, vector<int>& score) {
        vector<int> available(26, 0);
        for (char ch : letters) {
            available[ch - 'a']++;
        }
        int n = words.size();
        int best = 0;
        for (int mask = 0; mask < (1 << n); mask++) {  // each bit of mask says whether one word is written
            vector<int> need(26, 0);
            int total = 0;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    for (char ch : words[i]) {
                        need[ch - 'a']++;
                        total += score[ch - 'a'];
                    }
                }
            }
            bool fits = true;
            for (int k = 0; k < 26; k++) {
                if (need[k] > available[k]) {
                    fits = false;
                }
            }
            if (fits) {
                best = max(best, total);
            }
        }
        return best;
    }
};
