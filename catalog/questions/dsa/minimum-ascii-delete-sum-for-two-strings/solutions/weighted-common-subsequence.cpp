#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDeleteSum(string s1, string s2) {
        int m = (int)s1.size(), n = (int)s2.size();
        int total = 0;
        for (char c : s1) total += c;
        for (char c : s2) total += c;
        // above[j]: the most value the first i - 1 letters of s1 and the first j letters of s2 can both keep.
        vector<int> above(n + 1, 0), row(n + 1, 0);
        for (int i = 1; i <= m; i++) {
            char a = s1[i - 1];
            int value = a;
            row[0] = 0;
            for (int j = 1; j <= n; j++) {
                char b = s2[j - 1];
                int diag = above[j - 1], up = above[j], left = row[j - 1];
                if (a == b) {
                    // Keep the pair: it adds its value to the best without both letters.
                    row[j] = diag + value;
                } else {
                    // They can't be kept as a pair: leave out a (up) or leave out b (left).
                    row[j] = max(up, left);
                }
            }
            swap(above, row);
        }
        // A kept letter is saved in both strings, so its value comes off the total twice.
        return total - 2 * above[n];
    }
};
