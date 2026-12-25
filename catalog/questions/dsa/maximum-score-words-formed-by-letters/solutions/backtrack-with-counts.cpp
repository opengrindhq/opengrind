#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScoreWords(vector<string>& words, vector<char>& letters, vector<int>& score) {
        vector<int> available(26, 0);
        for (char ch : letters) {
            available[ch - 'a']++;
        }
        int best = 0;
        walk(words, score, available, 0, 0, best);
        return best;
    }

private:
    void walk(vector<string>& words, vector<int>& score, vector<int>& available, size_t start, int total, int& best) {
        best = max(best, total);
        for (size_t j = start; j < words.size(); j++) {
            vector<int> used;
            bool fits = true;
            int gained = 0;
            for (char ch : words[j]) {
                int k = ch - 'a';
                available[k]--;
                used.push_back(k);
                gained += score[k];
                if (available[k] < 0) { // this letter has run out
                    fits = false;
                    break;
                }
            }
            int reached = total + gained;
            if (fits) {
                walk(words, score, available, j + 1, reached, best);
            }
            for (int k : used) { // give the letters back
                available[k]++;
            }
        }
    }
};
