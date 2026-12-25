#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findWords(vector<string>& words) {
        const string rows[3] = {"qwertyuiop", "asdfghjkl", "zxcvbnm"};
        int rowOf[26];
        for (int number = 0; number < 3; number++) {
            for (char letter : rows[number]) rowOf[letter - 'a'] = number;
        }

        vector<string> result;
        for (const string& word : words) {
            string lower = word;
            for (char& letter : lower) letter = tolower(letter);
            int first = rowOf[lower[0] - 'a'];
            bool same = true;
            for (char letter : lower) {
                if (rowOf[letter - 'a'] != first) {
                    same = false;
                    break;
                }
            }
            if (same) result.push_back(word);
        }
        return result;
    }
};
