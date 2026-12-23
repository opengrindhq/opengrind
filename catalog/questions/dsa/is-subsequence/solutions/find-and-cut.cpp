class Solution {
public:
    bool isSubsequence(string s, string t) {
        string rest = t;
        for (char c : s) {
            size_t k = rest.find(c);
            if (k == string::npos) return false;
            // Cut just after the match: the next letter of s must come later.
            rest = rest.substr(k + 1);
        }
        return true;
    }
};
