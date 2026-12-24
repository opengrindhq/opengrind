#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // The digits a character can stand for: from low to high.
    static int low(char c) { return c == '*' ? 1 : c - '0'; }
    static int high(char c) { return c == '*' ? 9 : c - '0'; }

public:
    int numDecodings(string s) {
        const long long MOD = 1000000007LL;
        int n = (int)s.size();
        long long total = 0;
        // Walks to go on with: where the next piece starts, and the pieces taken.
        vector<pair<int, string>> pending = {{0, ""}};
        while (!pending.empty()) {
            auto [i, path] = pending.back();
            pending.pop_back();
            if (i == n) {
                total++;  // every character is used: path is one decoding
                continue;
            }
            for (int a = low(s[i]); a <= high(s[i]); a++) {
                if (a != 0) pending.push_back({i + 1, path + " " + to_string(a)});  // the piece is one character
            }
            if (i + 1 < n) {
                for (int a = low(s[i]); a <= high(s[i]); a++) {
                    for (int b = low(s[i + 1]); b <= high(s[i + 1]); b++) {
                        int code = a * 10 + b;
                        if (10 <= code && code <= 26) pending.push_back({i + 2, path + " " + to_string(code)});  // a pair
                    }
                }
            }
        }
        return (int)(total % MOD);
    }
};
