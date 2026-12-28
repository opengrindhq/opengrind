#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // The two touching letters become one when they match.
    static string join(const string& x, const string& y) {
        return x.back() == y.front() ? x + y.substr(1) : x + y;
    }

public:
    int minimizeConcatenatedLength(vector<string>& words) {
        vector<string> strings = {words[0]};
        for (size_t i = 1; i < words.size(); i++) {
            const string& word = words[i];
            vector<string> grown;
            for (const string& s : strings) {
                grown.push_back(join(s, word));  // the word goes on the right
                grown.push_back(join(word, s));  // the word goes on the left
            }
            strings = grown;
        }
        size_t shortest = strings[0].size();
        for (const string& s : strings) shortest = min(shortest, s.size());
        return (int)shortest;
    }
};
