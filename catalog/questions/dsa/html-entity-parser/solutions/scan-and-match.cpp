#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string entityParser(string text) {
        const vector<pair<string, char>> codes = {
            {"&quot;", '"'}, {"&apos;", '\''}, {"&amp;", '&'},
            {"&gt;", '>'}, {"&lt;", '<'}, {"&frasl;", '/'}};
        string out;
        size_t i = 0;
        while (i < text.size()) {
            bool matched = false;
            if (text[i] == '&') {
                for (const auto& code : codes) {
                    if (text.compare(i, code.first.size(), code.first) == 0) {
                        out += code.second;
                        i += code.first.size();
                        matched = true;
                        break;
                    }
                }
            }
            if (!matched) out += text[i++];
        }
        return out;
    }
};
