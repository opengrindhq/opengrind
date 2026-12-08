#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestPalindrome(string s) {
        // The separator is not a letter, so no match can run across the join.
        string t = s + "#" + string(s.rbegin(), s.rend());
        int n = t.size();
        vector<int> fail(n, 0);
        int k = 0;
        for (int i = 1; i < n; i++) {
            while (k > 0 && t[i] != t[k]) k = fail[k - 1];
            if (t[i] == t[k]) k++;
            fail[i] = k;
        }
        // k letters of s form a palindrome at the front; mirror the leftover tail onto the front.
        string tail(s.begin() + k, s.end());
        return string(tail.rbegin(), tail.rend()) + s;
    }
};
