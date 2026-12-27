#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int distinctSubsequences(string s) {
        const long long MOD = 1000000007LL;
        unordered_set<string> seen = {""};  // start with the empty string, so a letter alone has something to be added to
        for (char ch : s) {
            unordered_set<string> made;
            for (const string& t : seen) made.insert(t + ch);
            seen.insert(made.begin(), made.end());  // a set keeps one copy of a string made twice
        }
        return (int)(((long long)seen.size() - 1) % MOD);
    }
};
