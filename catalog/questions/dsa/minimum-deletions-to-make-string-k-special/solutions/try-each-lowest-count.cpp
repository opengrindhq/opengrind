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
            int cost = 0;
            for (int c : freq) {
                if (c == 0) continue;
                cost += c < low ? c : max(0, c - low - k);
            }
            best = min(best, cost);
        }
        return best;
    }
};
