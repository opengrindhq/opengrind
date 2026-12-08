#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int strStr(string haystack, string needle) {
        int m = (int)needle.size();
        vector<int> fail(m, 0);
        int k = 0;
        for (int i = 1; i < m; i++) {
            while (k > 0 && needle[i] != needle[k]) {
                k = fail[k - 1];
            }
            if (needle[i] == needle[k]) {
                k++;
            }
            fail[i] = k;
        }
        k = 0;
        for (int i = 0; i < (int)haystack.size(); i++) {
            while (k > 0 && haystack[i] != needle[k]) {
                k = fail[k - 1];
            }
            if (haystack[i] == needle[k]) {
                k++;
            }
            if (k == m) {
                return i - m + 1;
            }
        }
        return -1;
    }
};
