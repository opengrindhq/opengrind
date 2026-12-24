#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxVowels(string s, int k) {
        auto isVowel = [](char c) { return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u'; };
        int best = 0;
        for (int start = 0; start + k <= (int)s.size(); start++) {
            int count = 0;  // every letter of this window, from scratch
            for (int j = start; j < start + k; j++) count += isVowel(s[j]);
            best = max(best, count);
        }
        return best;
    }
};
