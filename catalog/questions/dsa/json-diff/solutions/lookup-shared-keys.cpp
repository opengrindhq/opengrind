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

static map<string, int> parse(const string& s) {
    map<string, int> table;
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
            string key = clean(part.substr(0, colon));
            int value = stoi(clean(part.substr(colon + 1)));
            table[key] = value;
        }
        pos = comma + 1;
    }
    return table;
}

class Solution {
public:
    vector<string> jsonDiff(string a, string b) {
        map<string, int> x = parse(a);
        map<string, int> y = parse(b);
        vector<string> out;
        for (const auto& [key, value] : x) {
            auto other = y.find(key);
            if (other != y.end() && other->second != value) out.push_back(key);
        }
        return out;
    }
};
