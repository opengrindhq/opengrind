#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countGoodSubsequences(string binary) {
        const long long MOD = 1000000007LL;
        unordered_set<string> seen;  // different good strings that start with 1
        int loneZero = 0;            // becomes 1 once a 0 is read: the single string 0 is good too
        for (char ch : binary) {
            if (ch == '0') loneZero = 1;
            unordered_set<string> made;
            for (const string& s : seen) made.insert(s + ch);
            if (ch == '1') made.insert(string(1, ch));  // only a 1 can start a new string
            seen.insert(made.begin(), made.end());      // a set keeps one copy of a string made twice
        }
        return (int)(((long long)seen.size() + loneZero) % MOD);
    }
};
