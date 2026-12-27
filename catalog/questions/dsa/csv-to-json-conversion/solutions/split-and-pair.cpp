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

static string joinWithCommas(const vector<string>& parts) {
    string joined;
    for (size_t i = 0; i < parts.size(); i++) {
        if (i > 0) joined += ",";
        joined += parts[i];
    }
    return joined;
}

class Solution {
public:
    string csvToJson(string text) {
        vector<string> pieces = splitOn(text, '\n');
        vector<string> lines;
        for (const string& piece : pieces) {
            if (!piece.empty()) lines.push_back(piece);
        }

        vector<string> header = splitOn(lines[0], ',');
        vector<string> objects;
        for (size_t r = 1; r < lines.size(); r++) {
            const string& row = lines[r];
            vector<string> values = splitOn(row, ',');
            vector<string> pairs;
            for (size_t c = 0; c < header.size(); c++) {
                string key = header[c];
                string value = values[c];
                pairs.push_back("\"" + key + "\":\"" + value + "\"");
            }
            objects.push_back("{" + joinWithCommas(pairs) + "}");
        }
        return "[" + joinWithCommas(objects) + "]";
    }
};
