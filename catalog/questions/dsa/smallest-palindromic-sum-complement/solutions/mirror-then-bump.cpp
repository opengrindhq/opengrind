#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minPalindromeGap(int x) {
        string bits;
        for (int v = x; v > 0; v >>= 1) bits.push_back((v & 1) ? '1' : '0');
        reverse(bits.begin(), bits.end());
        int n = bits.size();
        int half = (n + 1) / 2;
        int drop = n % 2;
        auto build = [&](const string& h) {
            string tail = h;
            reverse(tail.begin(), tail.end());
            string s = h + tail.substr(drop);
            long long v = 0;
            for (char c : s) v = v * 2 + (c - '0');
            return v;
        };
        string top = bits.substr(0, half);
        long long c = build(top);
        if (c > x) return (int)(c - x);
        int i = half - 1;
        while (i >= 0 && top[i] == '1') { top[i] = '0'; i--; }
        if (i < 0) return -1;
        top[i] = '1';
        return (int)(build(top) - x);
    }
};
