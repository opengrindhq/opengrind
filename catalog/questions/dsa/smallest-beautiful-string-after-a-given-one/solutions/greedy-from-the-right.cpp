#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestBeautifulString(string s, int k) {
        int n = s.size();
        vector<int> t(n);
        for (int i = 0; i < n; i++) t[i] = s[i] - 'a';
        for (int i = n - 1; i >= 0; i--) {
            for (int c = t[i] + 1; c < k; c++) {
                if ((i >= 1 && c == t[i - 1]) || (i >= 2 && c == t[i - 2])) continue;
                t[i] = c;
                for (int j = i + 1; j < n; j++) {
                    for (int d = 0; d < k; d++) {
                        if (d != t[j - 1] && (j < 2 || d != t[j - 2])) {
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
        return "";
    }
};
