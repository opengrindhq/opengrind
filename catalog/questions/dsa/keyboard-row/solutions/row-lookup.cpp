#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findWords(vector<string>& words) {
        const string rows[3] = {"qwertyuiop", "asdfghjkl", "zxcvbnm"};
        int rowOf[26];
        for (int r = 0; r < 3; r++) {
            for (char c : rows[r]) rowOf[c - 'a'] = r;
        }
        vector<string> result;
        for (const string& word : words) {
            int first = rowOf[tolower(word[0]) - 'a'];
            bool same = true;
            for (char c : word) {
                if (rowOf[tolower(c) - 'a'] != first) {
                    same = false;
                    break;
                }
            }
            if (same) result.push_back(word);
        }
        return result;
    }
};
