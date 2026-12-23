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

    // The fewest changes that turn word1 from letter i on into word2 from letter j on.
    int go(int i, int j) {
        string move;
        int fewest;
        if (i == (int)word1.size()) {
            fewest = (int)word2.size() - j;  // add every letter still wanted
        } else if (j == (int)word2.size()) {
            fewest = (int)word1.size() - i;  // remove every letter still there
        } else if (word1[i] == word2[j]) {
            move = "keep";
            fewest = go(i + 1, j + 1);
        } else {
            move = "remove";
            int remove = go(i + 1, j);
            move = "add";
            int add = go(i, j + 1);
            move = "swap";
            int swap = go(i + 1, j + 1);
            fewest = 1 + min({remove, add, swap});
        }
        return fewest;
    }
};
