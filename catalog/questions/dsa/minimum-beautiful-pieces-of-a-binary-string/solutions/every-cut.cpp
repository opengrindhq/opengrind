#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumBeautifulSubstrings(string s) {
        int n = s.size();
        int unreachable = n + 1;  // more pieces than any cut can have
        int answer = fewestFrom(s, 0);
        return answer < unreachable ? answer : -1;
    }

private:
    bool isBeautiful(const string& piece) {
        if (piece[0] != '1') return false;
        long long value = 0;
        for (char c : piece) value = value * 2 + (c - '0');
        while (value % 5 == 0) value /= 5;
        return value == 1;
    }

    // Fewest beautiful pieces for s from `start` on, trying every one that could come first.
    int fewestFrom(const string& s, int start) {
        int n = s.size();
        int unreachable = n + 1;
        if (start == n) return 0;
        int best = unreachable;
        for (int end = start + 1; end <= n; end++) {
            string piece = s.substr(start, end - start);
            if (isBeautiful(piece)) {
                int rest = fewestFrom(s, end);
                int count = rest + 1;
                best = min(best, count);
            }
        }
        return best;
    }
};
