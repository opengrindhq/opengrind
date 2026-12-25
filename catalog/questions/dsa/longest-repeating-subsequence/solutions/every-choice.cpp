#include <algorithm>
#include <string>
using namespace std;

class Solution {
    // i and j are the next index each copy may use.
    int best(const string& text, int i, int j) {
        int n = (int)text.size();
        if (i == n || j == n) {
            return 0;
        }
        int skipFirst = best(text, i + 1, j);
        int skipSecond = best(text, i, j + 1);
        int take = 0;
        if (i != j && text[i] == text[j]) {
            // The same letter at two indexes: both copies use it.
            take = 1 + best(text, i + 1, j + 1);
        }
        int answer = max({skipFirst, skipSecond, take});
        return answer;
    }

public:
    int longestRepeatingSubsequence(string text) {
        return best(text, 0, 0);
    }
};
