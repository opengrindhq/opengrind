#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> flattenObject(string text) {
        vector<string> out;
        vector<string> prefixes;  // one path prefix per open object, ending in a dot below the top
        string key;
        bool haveKey = false;
        size_t i = 0, n = text.size();
        auto isSpace = [](char c) { return c == ' ' || c == '\t' || c == '\n' || c == '\r'; };
        while (i < n) {
            char c = text[i];
            if (c == '{') {
                prefixes.push_back(prefixes.empty() ? string() : prefixes.back() + key + ".");
                haveKey = false;
                i++;
            } else if (c == '}') {
                prefixes.pop_back();
                i++;
            } else if (c == '"') {
                size_t j = text.find('"', i + 1);
                if (!haveKey) {
                    key = text.substr(i + 1, j - i - 1);
                    haveKey = true;
                } else {
                    out.push_back(prefixes.back() + key + "=" + text.substr(i, j - i + 1));
                    haveKey = false;
                }
                i = j + 1;
            } else if (isSpace(c) || c == ',' || c == ':') {
                i++;
            } else {
                // A number, true, false or null runs until the next separator.
                size_t j = i;
                while (j < n && !isSpace(text[j]) && text[j] != ',' && text[j] != '}') j++;
                out.push_back(prefixes.back() + key + "=" + text.substr(i, j - i));
                haveKey = false;
                i = j;
            }
        }
        return out;
    }
};
