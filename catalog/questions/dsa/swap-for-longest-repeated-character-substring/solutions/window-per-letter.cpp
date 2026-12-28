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
            int copies = total[letter];  // how many of this letter the whole text has
            if (copies == 0) continue;
            int left = 0, others = 0;  // others: letters in the window that aren't `letter`
            for (int right = 0; right < (int)text.size(); right++) {
                if (text[right] - 'a' != letter) others++;
                while (others > 1) {
                    if (text[left] - 'a' != letter) others--;
                    left++;
                }
                int size = right - left + 1;
                int length = min(size, copies);  // a swap can't add copies the text doesn't have
                best = max(best, length);
            }
        }
        return best;
    }
};
