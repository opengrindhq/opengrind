class Solution {
public:
    bool isSubsequence(string s, string t) {
        // i: how many letters of s are found, so s[i] is the letter needed next.
        size_t i = 0;
        for (size_t j = 0; j < t.size(); j++) {
            char c = t[j];
            if (i < s.size() && s[i] == c) i++;
        }
        return i == s.size();
    }
};
