#include <algorithm>
#include <map>
#include <string>
#include <unordered_map>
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

class Solution {
public:
    vector<string> mergeObjectsById(vector<string>& first, vector<string>& second) {
        unordered_map<int, map<string, int>> merged;
        for (const string& s : first) {
            map<string, int> obj = parseObject(s);
            merged[obj["id"]] = obj;
        }
        for (const string& s : second) {
            map<string, int> obj = parseObject(s);
            map<string, int>& into = merged[obj["id"]];
            for (const auto& e : obj) into[e.first] = e.second;
        }
        vector<int> ids;
        for (const auto& e : merged) ids.push_back(e.first);
        sort(ids.begin(), ids.end());
        vector<string> out;
        for (int id : ids) {
            string text = "{\"id\": " + to_string(id);
            for (const auto& e : merged[id]) {
                if (e.first != "id") text += ", \"" + e.first + "\": " + to_string(e.second);
            }
            out.push_back(text + "}");
        }
        return out;
    }
};
