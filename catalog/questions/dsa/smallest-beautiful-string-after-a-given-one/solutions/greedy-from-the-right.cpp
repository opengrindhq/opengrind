#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestBeautifulString(string s, int k) {
        int n = s.size();
        vector<int> t(n);
        for (int x = 0; x < n; x++) t[x] = s[x] - 'a';
        // The last position that can take a later letter keeps the most of s, so it is the one to change.
        for (int i = n - 1; i >= 0; i--) {
            int old = t[i];
            int oneBack = i >= 1 ? t[i - 1] : -1;
            int twoBack = i >= 2 ? t[i - 2] : -1;
            for (int c = old + 1; c < k; c++) {
                if (c != oneBack && c != twoBack) {
                    t[i] = c;
                    for (int j = i + 1; j < n; j++) {
                        int prevOne = t[j - 1];
                        int prevTwo = j >= 2 ? t[j - 2] : -1;
                        // At most two letters are ruled out and k >= 4, so this always finds one.
                        for (int d = 0; d < k; d++) {
                            if (d != prevOne && d != prevTwo) {
                                t[j] = d;
                                break;
                            }
                        }
                    }
                    string out(n, 'a');
                    for (int x = 0; x < n; x++) out[x] = char('a' + t[x]);
                    return out;
                }
            }
        }
        return "";
    }
};
