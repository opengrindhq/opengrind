#include <algorithm>
#include <cctype>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string arrangeWords(string text) {
        vector<string> words;
        stringstream reader(text);
        string piece;
        size_t longest = 0;
        while (reader >> piece) {
            words.push_back(piece);
            longest = max(longest, piece.size());
        }
        vector<vector<string>> buckets(longest + 1);
        // Words go into the bucket for their length in reading order, so equal-length words keep their order.
        for (const string& word : words) {
            size_t length = word.size();
            string lowered = word;
            for (char& ch : lowered) ch = (char)tolower(ch);
            buckets[length].push_back(lowered);
        }
        string result;
        for (size_t size = 1; size <= longest; size++) {
            for (const string& word : buckets[size]) {
                if (!result.empty()) result += ' ';
                result += word;
            }
        }
        result[0] = (char)toupper(result[0]);
        return result;
    }
};
