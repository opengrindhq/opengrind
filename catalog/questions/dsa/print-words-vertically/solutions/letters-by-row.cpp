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
        for (const string& w : words) longest = max(longest, w.size());
        vector<string> rows;
        for (size_t i = 0; i < longest; i++) {
            string row;
            for (const string& w : words) row += (i < w.size() ? w[i] : ' ');
            while (!row.empty() && row.back() == ' ') row.pop_back();
            rows.push_back(row);
        }
        return rows;
    }
};
