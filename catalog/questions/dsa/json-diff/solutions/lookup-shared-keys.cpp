#include <map>
#include <string>
#include <vector>
using namespace std;

static string clean(const string& text) {
    string out;
    for (char c : text) {
        if (c != ' ' && c != '"') out += c;
    }
    return out;
}

static map<string, int> parseObject(const string& s) {
    map<string, int> out;
    size_t start = s.find('{') + 1;
    size_t end = s.rfind('}');
    string body = s.substr(start, end - start);
    size_t pos = 0;
    while (pos < body.size()) {
        size_t comma = body.find(',', pos);
        if (comma == string::npos) comma = body.size();
        string part = body.substr(pos, comma - pos);
        size_t colon = part.find(':');
        if (colon != string::npos) {
            out[clean(part.substr(0, colon))] = stoi(clean(part.substr(colon + 1)));
        }
        pos = comma + 1;
    }
    return out;
}

class Solution {
public:
    vector<string> jsonDiff(string a, string b) {
        map<string, int> x = parseObject(a);
        map<string, int> y = parseObject(b);
        vector<string> out;
        for (const auto& entry : x) {
            auto it = y.find(entry.first);
            if (it != y.end() && it->second != entry.second) {
                out.push_back(entry.first);
            }
        }
        return out;
    }
};
