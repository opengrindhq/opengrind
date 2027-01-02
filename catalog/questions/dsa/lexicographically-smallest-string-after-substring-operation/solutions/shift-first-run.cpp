#include <string>
using namespace std;

class Solution {
public:
    string smallestString(string s) {
        int n = s.size();
        int start = 0;
        while (start < n && s[start] == 'a') start++;
        if (start == n) {
            // Every letter is an a, so the last one is the cheapest to change, and it becomes a z.
            s[n - 1] = 'z';
            return s;
        }
        for (int end = start; end < n && s[end] != 'a'; end++) s[end]--;
        return s;
    }
};
