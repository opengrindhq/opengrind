#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int expressiveWords(string s, vector<string>& words) {
        size_t n = s.size();
        int count = 0;
        for (const string& word : words) {
            size_t m = word.size();
            size_t i = 0, j = 0;
            bool ok = true;
            while (i < n && j < m) {
                if (s[i] != word[j]) {
                    ok = false;
                    break;
                }
                // Measure the run of this letter in s and in the word.
                char letter = s[i];
                size_t iEnd = i, jEnd = j;
                while (iEnd < n && s[iEnd] == letter) iEnd++;
                while (jEnd < m && word[jEnd] == letter) jEnd++;
                size_t inWord = jEnd - j, inS = iEnd - i;
                // Equal runs match. Otherwise the word's run must grow to three or more letters.
                if (inWord != inS && (inS < 3 || inWord > inS)) {
                    ok = false;
                    break;
                }
                i = iEnd;
                j = jEnd;
            }
            if (ok && i == n && j == m) count++;
        }
        return count;
    }
};
