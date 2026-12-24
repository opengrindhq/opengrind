#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void reverseWords(vector<char>& s) {
        int n = s.size();
        reverse(s.begin(), s.end());
        int start = 0;
        for (int i = 0; i <= n; i++) {
            if (i == n || s[i] == ' ') {
                int first = start, last = i - 1;
                reverse(s.begin() + first, s.begin() + last + 1);
                start = i + 1;
            }
        }
    }
};
