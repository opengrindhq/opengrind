class Solution {
public:
    vector<int> countByClass(string text) {
        int letters = 0, digits = 0, spaces = 0;
        for (char ch : text) {
            if (ch == '$') break;
            if (ch >= 'a' && ch <= 'z') letters++;
            else if (ch >= '0' && ch <= '9') digits++;
            else if (ch == ' ' || ch == '\t' || ch == '\n') spaces++;
        }
        return {letters, digits, spaces};
    }
};
