#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int countSubstrings(string s, string t) {
        int n = s.size(), m = t.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int differ = 0;  // positions that differ so far, walking right from s[i] and t[j]
                int pairs = 0;   // pairs that start here and differ in exactly one position
                for (int k = 0; k < min(n - i, m - j); k++) {
                    int a = i + k, b = j + k;  // the two positions compared now
                    if (s[a] != t[b]) differ++;
                    if (differ == 2) break;
                    if (differ == 1) pairs++;
                }
                total += pairs;
            }
        }
        return total;
    }
};
