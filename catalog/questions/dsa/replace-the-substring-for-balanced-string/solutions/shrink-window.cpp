#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int balancedString(string s) {
        int n = s.size(), target = n / 4;
        string letters = "QWER";
        vector<int> count(128, 0), surplus(128, 0), inside(128, 0);
        for (char ch : s) count[ch]++;
        // How many extra copies of each over-used letter the overwritten stretch has to hold.
        bool any = false;
        for (char letter : letters) {
            int have = count[letter];
            int extra = have - target;
            if (extra > 0) {
                surplus[letter] = extra;
                any = true;
            }
        }
        if (!any) return 0;
        int best = n, left = 0;
        for (int right = 0; right < n; right++) {
            char ch = s[right];
            inside[ch]++;
            while (true) {
                int length = right - left + 1;
                // Extra copies the window still lacks, over all the over-used letters.
                int missing = 0;
                for (char c : letters) missing += max(0, surplus[c] - inside[c]);
                if (missing > 0) break;
                best = min(best, length);
                char dropped = s[left];
                inside[dropped]--;
                left++;
            }
        }
        return best;
    }
};
