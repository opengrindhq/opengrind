#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minSegments(string s) {
        int best = INT_MAX;
        for (char letter = 'a'; letter <= 'z'; letter++) {
            string t;
            for (char ch : s) {
                if (ch != letter) t += ch;
            }
            vector<int> last(26, -1);
            int count = 0, start = 0;
            for (int i = 0; i < (int)t.size(); i++) {
                int c = t[i] - 'a';
                if (last[c] >= start) {
                    count++;
                    start = i;
                }
                last[c] = i;
            }
            if (!t.empty()) count++;
            best = min(best, count);
        }
        return best;
    }
};
