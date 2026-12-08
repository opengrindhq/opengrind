class Solution {
public:
    int canBeTypedWords(string text, string brokenLetters) {
        bool broken[26] = {false};
        for (char c : brokenLetters) {
            broken[c - 'a'] = true;
        }
        int typed = 0;
        bool wordOk = true;
        for (size_t i = 0; i <= text.size(); i++) {
            if (i == text.size() || text[i] == ' ') {
                if (wordOk) typed++;
                wordOk = true;
            } else if (broken[text[i] - 'a']) {
                wordOk = false;
            }
        }
        return typed;
    }
};
