class Solution {
public:
    void reverseString(vector<char>& s) {
        vector<char> backwards(s.rbegin(), s.rend());
        for (int i = 0; i < (int)s.size(); i++) s[i] = backwards[i];
    }
};
