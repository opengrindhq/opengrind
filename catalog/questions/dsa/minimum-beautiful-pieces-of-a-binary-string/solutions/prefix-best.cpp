#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isBeautiful(const string& piece) {
        if (piece[0] != '1') return false;
        long long value = 0;
        for (char c : piece) value = value * 2 + (c - '0');
        while (value % 5 == 0) value /= 5;
        return value == 1;
    }

    int minimumBeautifulSubstrings(string s) {
        int n = s.size();
        int unreachable = n + 1;  // more pieces than any cut can have
        // best[i] is the fewest beautiful pieces that cover the first i digits.
        vector<int> best(n + 1, unreachable);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (int start = 0; start < end; start++) {
                if (best[start] < unreachable && isBeautiful(s.substr(start, end - start))) {
                    int count = best[start] + 1;
                    best[end] = min(best[end], count);
                }
            }
        }
        return best[n] < unreachable ? best[n] : -1;
    }
};
