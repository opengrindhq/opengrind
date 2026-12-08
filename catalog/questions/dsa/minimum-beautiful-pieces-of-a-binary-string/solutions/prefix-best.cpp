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
        int unreachable = n + 1;
        vector<int> best(n + 1, unreachable);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (int start = 0; start < end; start++) {
                if (best[start] < unreachable && isBeautiful(s.substr(start, end - start)))
                    best[end] = min(best[end], best[start] + 1);
            }
        }
        return best[n] < unreachable ? best[n] : -1;
    }
};
