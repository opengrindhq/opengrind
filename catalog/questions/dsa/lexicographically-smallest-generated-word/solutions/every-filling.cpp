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
        vector<int> free;
        for (int p = 0; p < size; p++) {
            if (!fixed[p]) free.push_back(p);
        }
        // Fill the free letters with a's and b's, in dictionary order, until no F window spells str2.
        while (true) {
            string tried = word;
            int broken = 0;
            while (broken < n && (str1[broken] == 'T' || tried.compare(broken, m, str2) != 0)) broken++;
            if (broken == n) return tried;
            int k = (int)free.size() - 1;
            while (k >= 0 && word[free[k]] == 'b') {
                word[free[k]] = 'a';
                k--;
            }
            if (k < 0) return "";
            word[free[k]] = 'b';
        }
    }
};
