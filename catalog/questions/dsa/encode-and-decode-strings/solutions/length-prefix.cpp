#include <string>
#include <vector>
using namespace std;

class Codec {
public:
    string encode(vector<string>& strs) {
        string s;
        for (const string& word : strs) {
            string header = to_string(word.size()) + ":";  // the length, and a colon where its digits end
            size_t start = s.size();  // where this header goes
            s += header + word;
        }
        return s;
    }

    vector<string> decode(string s) {
        vector<string> out;
        size_t i = 0;
        while (i < s.size()) {
            size_t j = s.find(':', i);  // the first colon from i ends the length
            string digits = s.substr(i, j - i);
            size_t n = stoul(digits);
            string word = s.substr(j + 1, n);  // n characters, taken whole: never searched
            out.push_back(word);
            i = j + 1 + n;
        }
        return out;
    }
};
