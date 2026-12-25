#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> commonChars(vector<string>& words) {
        vector<int> least = countLetters(words[0]);  // the fewest copies of each letter in any word so far
        for (size_t w = 1; w < words.size(); w++) {
            vector<int> here = countLetters(words[w]);
            for (int i = 0; i < 26; i++) least[i] = min(least[i], here[i]);
        }
        vector<string> answer;
        for (int i = 0; i < 26; i++) {
            string letter(1, (char)('a' + i));
            for (int t = 0; t < least[i]; t++) answer.push_back(letter);
        }
        return answer;
    }

private:
    vector<int> countLetters(const string& word) {
        vector<int> table(26, 0);
        for (char ch : word) table[ch - 'a']++;
        return table;
    }
};
