#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minAnagramLength(string s) {
        int n = s.size();
        vector<int> total(26, 0);
        for (char c : s) total[c - 'a']++;
        // Every piece holds the same letters, so the piece count divides each letter's total.
        int g = 0;
        for (int c : total) g = gcd(g, c);
        // Try the most pieces first: that gives the shortest t, and the first match is the answer.
        for (int pieces = g; pieces >= 1; pieces--) {
            if (g % pieces != 0) continue;
            int length = n / pieces;
            vector<int> first(26, 0);
            for (int i = 0; i < length; i++) first[s[i] - 'a']++;
            bool ok = true;
            for (int start = length; start < n && ok; start += length) {
                vector<int> cur(26, 0);
                for (int i = start; i < start + length; i++) cur[s[i] - 'a']++;
                ok = (cur == first);
            }
            if (ok) return length;
        }
        return n;
    }
};
