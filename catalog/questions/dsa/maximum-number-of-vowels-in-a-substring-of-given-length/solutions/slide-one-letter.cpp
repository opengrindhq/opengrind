#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxVowels(string s, int k) {
        auto isVowel = [](char c) { return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u'; };
        int count = 0;  // the first window, counted once
        for (int i = 0; i < k; i++) count += isVowel(s[i]);
        int best = count;
        for (int i = k; i < (int)s.size(); i++) {
            int left = i - k;  // the letter that drops out of the window
            int entering = isVowel(s[i]) ? 1 : 0;
            int leaving = isVowel(s[left]) ? 1 : 0;
            count += entering - leaving;
            best = max(best, count);
        }
        return best;
    }
};
