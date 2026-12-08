#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string reverseWords(string s) {
        int n = (int)s.size();
        int start = 0;
        for (int i = 0; i <= n; i++) {
            if (i == n || s[i] == ' ') {
                int lo = start, hi = i - 1;
                while (lo < hi) {
                    swap(s[lo], s[hi]);
                    lo++;
                    hi--;
                }
                start = i + 1;
            }
        }
        return s;
    }
};
