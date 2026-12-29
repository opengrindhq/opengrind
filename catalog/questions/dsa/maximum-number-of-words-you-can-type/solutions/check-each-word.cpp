class Solution {
public:
    int canBeTypedWords(string text, string brokenLetters) {
        bool broken[26] = {false};
        for (char key : brokenLetters) {
            broken[key - 'a'] = true;
        }
        int typed = 0;
        stringstream words(text);
        string word;
        while (words >> word) {
            bool canType = true;
            for (char letter : word) {
                if (broken[letter - 'a']) {
                    canType = false;
                    break;
                }
            }
            if (canType) typed++;
        }
        return typed;
    }
};
