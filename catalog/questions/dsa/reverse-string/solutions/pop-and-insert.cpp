class Solution {
public:
    void reverseString(vector<char>& s) {
        for (int i = 1; i < (int)s.size(); i++) {
            char ch = s[i];
            // Every character before place i shifts one place right.
            for (int j = i; j > 0; j--) s[j] = s[j - 1];
            s[0] = ch;
        }
    }
};
