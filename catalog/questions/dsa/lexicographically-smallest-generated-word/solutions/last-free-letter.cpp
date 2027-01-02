#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestWord(string str1, string str2) {
        int n = str1.size(), m = str2.size();
        int size = n + m - 1;
        string word(size, 'a');
        vector<bool> fixed(size, false);
        // Every T clue fixes its whole window. Two clues that disagree make the answer impossible.
        for (int i = 0; i < n; i++) {
            if (str1[i] == 'T') {
                for (int j = 0; j < m; j++) {
                    int p = i + j;
                    if (fixed[p] && word[p] != str2[j]) return "";
                    word[p] = str2[j];
                    fixed[p] = true;
                }
            }
        }
        // An F clue fails only when its window spells str2. Break it at its last free letter, which is
        // the smallest change to the word.
        for (int i = 0; i < n; i++) {
            string window = word.substr(i, m);
            if (str1[i] == 'F' && window == str2) {
                int last = i + m - 1;
                while (last >= i && fixed[last]) last--;
                if (last < i) return "";
                word[last] = 'b';
                fixed[last] = true;
            }
        }
        return word;
    }
};
