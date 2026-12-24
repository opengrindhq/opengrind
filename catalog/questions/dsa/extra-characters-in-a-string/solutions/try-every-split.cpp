#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minExtraChar(string s, vector<string>& dictionary) {
        unordered_set<string> words(dictionary.begin(), dictionary.end());
        return fewestFrom(s, words, 0);
    }

private:
    // The fewest extra letters from position i to the end, trying every choice, with no saved answers.
    int fewestFrom(const string& s, const unordered_set<string>& words, int i) {
        int n = s.size();
        if (i == n) {
            return 0;
        }
        int rest = fewestFrom(s, words, i + 1);  // leave this one letter over
        int leave = rest + 1;
        int result = leave;
        for (int end = i + 1; end <= n; end++) {
            string piece = s.substr(i, end - i);  // or take a word that starts here
            if (words.count(piece)) {
                int take = fewestFrom(s, words, end);
                result = min(result, take);
            }
        }
        return result;
    }
};
