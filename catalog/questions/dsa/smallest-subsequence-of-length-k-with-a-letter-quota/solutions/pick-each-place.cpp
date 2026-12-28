#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestSubsequence(string s, int k, char letter, int repetition) {
        int n = s.size();
        vector<int> spots;  // where the copies of letter stand
        for (int i = 0; i < n; i++) {
            if (s[i] == letter) spots.push_back(i);
        }
        string picks;
        int got = 0;    // copies of letter picked so far
        int start = 0;  // the first position this place may use
        for (int place = 0; place < k; place++) {
            int after = k - place - 1;    // places still to fill after this one
            int owed = repetition - got;  // copies the quota still needs
            int room = n - after - 1;     // a pick past here leaves too few characters
            int last = room;
            if (owed > 0) {
                last = min(last, spots[(int)spots.size() - owed]);  // a pick past here leaves too few copies
            }
            int best = -1;
            for (int i = start; i <= last; i++) {
                if (owed > after && s[i] != letter) continue;  // every place left must hold letter
                if (best == -1 || s[i] < s[best]) best = i;
            }
            picks.push_back(s[best]);
            if (s[best] == letter) got++;
            start = best + 1;
        }
        return picks;
    }
};
