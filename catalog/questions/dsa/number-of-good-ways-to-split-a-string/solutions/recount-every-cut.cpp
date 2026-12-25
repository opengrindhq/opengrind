#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int numSplits(string s) {
        int n = s.size();
        int good = 0;
        for (int i = 1; i < n; i++) {
            // The cut before position i leaves s[0..i-1] on the left and s[i..n-1] on the right.
            unordered_set<char> left(s.begin(), s.begin() + i);
            unordered_set<char> right(s.begin() + i, s.end());
            if (left.size() == right.size()) good++;
        }
        return good;
    }
};
