#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> movesToStamp(string stamp, string target) {
        int m = stamp.size(), n = target.size(), last = n - m;
        string board = target;
        // matches[s]: how many spots of the window at s already fit the stamp or are question marks.
        vector<int> matches(last + 1, 0);
        vector<int> ready;
        for (int s = 0; s <= last; s++) {
            for (int j = 0; j < m; j++) {
                if (board[s + j] == stamp[j]) matches[s]++;
            }
            if (matches[s] == m) ready.push_back(s);
        }
        vector<int> undone;
        for (size_t head = 0; head < ready.size(); head++) {
            int s = ready[head];
            bool blank = true;
            for (int p = s; p < s + m; p++) {
                if (board[p] != '?') blank = false;
            }
            if (blank) continue;
            undone.push_back(s);
            for (int p = s; p < s + m; p++) {
                char letter = board[p];
                if (letter == '?') continue;
                board[p] = '?';
                for (int t = max(0, p - m + 1); t <= min(p, last); t++) {
                    if (letter != stamp[p - t] && ++matches[t] == m) ready.push_back(t);
                }
            }
        }
        for (char c : board) {
            if (c != '?') return {};
        }
        reverse(undone.begin(), undone.end());
        return undone;
    }
};
