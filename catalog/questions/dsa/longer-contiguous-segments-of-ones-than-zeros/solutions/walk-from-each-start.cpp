#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    bool checkZeroOnes(string s) {
        int longest[2] = {0, 0};
        int n = s.size();
        for (int start = 0; start < n; start++) {
            int end = start;
            while (end < n && s[end] == s[start]) {
                end++;
            }
            int length = end - start;
            int k = s[start] - '0';
            longest[k] = max(longest[k], length);
        }
        return longest[1] > longest[0];
    }
};
