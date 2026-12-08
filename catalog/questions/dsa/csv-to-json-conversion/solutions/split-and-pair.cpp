#include <string>
#include <vector>
using namespace std;

static vector<string> splitOn(const string& s, char sep) {
    vector<string> parts;
    size_t start = 0;
    while (true) {
        size_t pos = s.find(sep, start);
        if (pos == string::npos) {
            parts.push_back(s.substr(start));
            break;
        }
        parts.push_back(s.substr(start, pos - start));
        start = pos + 1;
    }
    return parts;
}

class Solution {
public:
    string csvToJson(string text) {
        vector<string> lines;
        for (const string& line : splitOn(text, '\n')) {
            if (!line.empty()) lines.push_back(line);
        }
        vector<string> header = splitOn(lines[0], ',');
        string out = "[";
        for (size_t r = 1; r < lines.size(); r++) {
            vector<string> values = splitOn(lines[r], ',');
            if (r > 1) out += ",";
            out += "{";
            for (size_t c = 0; c < header.size(); c++) {
                if (c > 0) out += ",";
                out += "\"" + header[c] + "\":\"" + values[c] + "\"";
            }
            out += "}";
        }
        return out + "]";
    }
};
