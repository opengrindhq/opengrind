#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

static map<string, int> parseObject(const string& s) {
    map<string, int> out;
    string body = s.substr(1, s.size() - 2);
    size_t pos = 0;
    while (pos < body.size()) {
        size_t end = body.find(", ", pos);
        if (end == string::npos) end = body.size();
        size_t colon = body.find(": ", pos);
        string key = body.substr(pos + 1, colon - pos - 2);
        out[key] = stoi(body.substr(colon + 2, end - colon - 2));
        pos = end + 2;
    }
    return out;
}

static string writeObject(const map<string, int>& obj) {
    string text = "{\"id\": " + to_string(obj.at("id"));
    for (const auto& e : obj) {
        if (e.first != "id") text += ", \"" + e.first + "\": " + to_string(e.second);
    }
    return text + "}";
}

class Solution {
public:
    vector<string> mergeObjectsById(vector<string>& first, vector<string>& second) {
        vector<map<string, int>> a, b, out;
        for (const string& s : first) a.push_back(parseObject(s));
        for (const string& s : second) b.push_back(parseObject(s));
        vector<bool> used(b.size(), false);
        for (const auto& x : a) {
            map<string, int> obj = x;
            for (size_t j = 0; j < b.size(); j++) {
                const map<string, int>& y = b[j];
                if (y.at("id") == x.at("id")) {
                    for (const auto& e : y) obj[e.first] = e.second;
                    used[j] = true;
                    break;
                }
            }
            out.push_back(obj);
        }
        for (size_t j = 0; j < b.size(); j++) {
            if (!used[j]) out.push_back(b[j]);
        }
        sort(out.begin(), out.end(), [](const map<string, int>& o, const map<string, int>& p) {
            return o.at("id") < p.at("id");
        });
        vector<string> texts;
        for (const auto& o : out) texts.push_back(writeObject(o));
        return texts;
    }
};
