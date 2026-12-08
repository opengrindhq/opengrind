#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string longestPrefix(string s) {
        int n = s.size();
        vector<int> best(n, 0);
        int k = 0;
        for (int i = 1; i < n; i++) {
            while (k > 0 && s[i] != s[k]) {
                k = best[k - 1];
            }
            if (s[i] == s[k]) {
                k++;
            }
            best[i] = k;
        }
        return s.substr(0, best[n - 1]);
    }
};
