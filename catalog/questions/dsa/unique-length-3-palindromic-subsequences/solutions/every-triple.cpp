#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countPalindromicSubsequence(string s) {
        unordered_set<string> found;
        int n = (int)s.size();
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                for (int k = j + 1; k < n; k++)
                    if (s[i] == s[k]) found.insert({s[i], s[j], s[k]});
        return (int)found.size();
    }
};
