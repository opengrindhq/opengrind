#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string arrangeWords(string text) {
        // Words go into the bucket for their length in reading order, so equal-length words keep their order.
        vector<vector<string>> buckets(text.size() + 1);
        string word;
        for (char ch : text) {
            if (ch == ' ') {
                if (!word.empty()) buckets[word.size()].push_back(word);
                word.clear();
            } else {
                word += (char)tolower(ch);
            }
        }
        if (!word.empty()) buckets[word.size()].push_back(word);
        string result;
        for (const auto& bucket : buckets) {
            for (const auto& w : bucket) {
                if (!result.empty()) result += ' ';
                result += w;
            }
        }
        result[0] = (char)toupper(result[0]);
        return result;
    }
};
