#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool repeatedSubstringPattern(string s) {
        int n = (int)s.size();
        vector<int> border(n, 0);
        int k = 0;
        for (int i = 1; i < n; i++) {
            while (k > 0 && s[i] != s[k]) {
                k = border[k - 1];
            }
            if (s[i] == s[k]) {
                k++;
            }
            border[i] = k;
        }
        int period = n - border[n - 1];
        int spare = n % period;
        return border[n - 1] > 0 && spare == 0;
    }
};
