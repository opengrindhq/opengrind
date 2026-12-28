#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> printVertically(string s) {
        vector<string> words;
        string current;
        for (char c : s) {
            if (c == ' ') {
                words.push_back(current);
                current.clear();
            } else {
                current += c;
            }
        }
        words.push_back(current);
        size_t longest = 0;
        for (const string& word : words) longest = max(longest, word.size());
        vector<string> rows;
        for (size_t i = 0; i < longest; i++) {
            string padded;
            for (const string& word : words) {
                padded += (i < word.size() ? word[i] : ' ');
            }
            size_t end = padded.size();
            while (end > 0 && padded[end - 1] == ' ') end--;
            string row = padded.substr(0, end);
            rows.push_back(row);
        }
        return rows;
    }
};
