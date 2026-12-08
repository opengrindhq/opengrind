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
        for (char c : s) count[c]++;
        bool any = false;
        for (char c : letters) {
            if (count[c] > target) {
                surplus[c] = count[c] - target;
                any = true;
            }
        }
        if (!any) return 0;
        int best = n, left = 0;
        for (int right = 0; right < n; right++) {
            inside[s[right]]++;
            while (true) {
                bool covered = true;
                for (char c : letters) {
                    if (inside[c] < surplus[c]) covered = false;
                }
                if (!covered) break;
                best = min(best, right - left + 1);
                inside[s[left]]--;
                left++;
            }
        }
        return best;
    }
};
