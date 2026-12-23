#include <string>
using namespace std;

class Solution {
public:
    int strStr(string haystack, string needle) {
        int n = (int)haystack.size(), m = (int)needle.size();
        for (int start = 0; start < n - m + 1; start++) {
            int k = 0;
            while (k < m && haystack[start + k] == needle[k]) {
                k++;
            }
            if (k == m) {
                return start;
            }
        }
        return -1;
    }
};
