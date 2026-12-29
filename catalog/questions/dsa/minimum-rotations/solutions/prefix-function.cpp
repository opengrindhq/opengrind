#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minRotations(string s) {
        int n = s.size();
        // border[i] is the length of the longest border of the first i + 1 letters.
        vector<int> border(n, 0);
        int same = 0;
        for (int i = 1; i < n; i++) {
            while (same > 0 && s[i] != s[same]) same = border[same - 1];
            if (s[i] == s[same]) same++;
            border[i] = same;
        }
        int turns = n - border[n - 1];
        return n % turns == 0 ? turns : n;
    }
};
