#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRepOpt1(string text) {
        vector<int> total(26, 0);
        for (char ch : text) total[ch - 'a']++;
        int best = 0;
        for (int letter = 0; letter < 26; letter++) {
            if (total[letter] == 0) continue;
            int left = 0, others = 0;
            for (int right = 0; right < (int)text.size(); right++) {
                if (text[right] - 'a' != letter) others++;
                while (others > 1) {
                    if (text[left] - 'a' != letter) others--;
                    left++;
                }
                best = max(best, min(right - left + 1, total[letter]));
            }
        }
        return best;
    }
};
