#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minDistance(string word1, string word2) {
        this->word1 = word1;
        this->word2 = word2;
        int answer = go(0, 0);
        return answer;
    }

private:
    string word1, word2;

    // The fewest steps that make word1 from letter i on and word2 from letter j on equal.
    int go(int i, int j) {
        string move;
        int fewest;
        if (i == (int)word1.size()) {
            fewest = (int)word2.size() - j;  // delete every letter left in word2
        } else if (j == (int)word2.size()) {
            fewest = (int)word1.size() - i;  // delete every letter left in word1
        } else if (word1[i] == word2[j]) {
            move = "keep";
            fewest = go(i + 1, j + 1);
        } else {
            move = "word1";
            int drop1 = go(i + 1, j);
            move = "word2";
            int drop2 = go(i, j + 1);
            fewest = 1 + min(drop1, drop2);
        }
        return fewest;
    }
};
