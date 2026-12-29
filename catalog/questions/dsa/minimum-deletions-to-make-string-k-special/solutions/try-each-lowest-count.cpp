#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDeletions(string word, int k) {
        vector<int> freq(26, 0);
        for (char ch : word) {
            freq[ch - 'a']++;
        }
        int best = (int)word.size();
        for (int low : freq) {
            if (low == 0) continue;
            int cap = low + k; // the most copies any letter may keep
            int removed = 0;
            int trimmed = 0;
            for (int c : freq) {
                if (c < low) {
                    removed += c; // too rare to keep: delete the whole letter
                } else {
                    trimmed += max(0, c - cap); // trim down to the cap
                }
            }
            int cost = removed + trimmed;
            best = min(best, cost);
        }
        return best;
    }
};
