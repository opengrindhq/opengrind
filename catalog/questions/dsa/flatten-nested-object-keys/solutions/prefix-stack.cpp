#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> flattenObject(string text) {
        vector<string> out;
        vector<string> prefixes;  // one path prefix per open object, ending in a dot below the top
        string key;               // the key waiting for its value
        bool haveKey = false;
        size_t i = 0, n = text.size();
        while (i < n) {
            char c = text[i];
            size_t j = i + 1;  // one past the end of the piece that starts at i
            if (c == '{') {
                prefixes.push_back(prefixes.empty() ? string() : prefixes.back() + key + ".");
                haveKey = false;
            } else if (c == '}') {
                prefixes.pop_back();
            } else if (c == '"') {
                j = text.find('"', i + 1) + 1;
                if (!haveKey) {
                    key = text.substr(i + 1, j - i - 2);
                    haveKey = true;
                } else {
                    out.push_back(prefixes.back() + key + "=" + text.substr(i, j - i));
                    haveKey = false;
                }
            } else if (!isSpace(c) && c != ',' && c != ':') {
                // A number, true, false or null runs until the next separator.
                while (j < n && !isSpace(text[j]) && text[j] != ',' && text[j] != '}') j++;
                out.push_back(prefixes.back() + key + "=" + text.substr(i, j - i));
                haveKey = false;
            }
            // Step over the spaces, commas and colons before the next piece.
            i = j;
            while (i < n && (isSpace(text[i]) || text[i] == ',' || text[i] == ':')) i++;
        }
        return out;
    }

private:
    static bool isSpace(char c) { return c == ' ' || c == '\t' || c == '\n' || c == '\r'; }
};
