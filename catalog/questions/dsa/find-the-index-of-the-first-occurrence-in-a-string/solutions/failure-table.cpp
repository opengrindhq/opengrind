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
            char letter = haystack[i];
            while (k > 0 && letter != needle[k]) {
                k = fail[k - 1];
            }
            if (letter == needle[k]) {
                k++;
            }
            // The earliest start not ruled out yet.
            int start = i - k + 1;
            if (k == m) {
                return start;
            }
        }
        return -1;
    }
};
