class Solution {
public:
    int canBeTypedWords(string text, string brokenLetters) {
        int typed = 0;
        stringstream words(text);
        string word;
        while (words >> word) {
            bool canType = true;
            for (char letter : word) {
                for (char key : brokenLetters) {
                    if (key == letter) {
                        canType = false;
                        break;
                    }
                }
                if (!canType) break;
            }
            if (canType) typed++;
        }
        return typed;
    }
};
