#include <memory>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    struct Value;
    using Entries = vector<pair<string, shared_ptr<Value>>>;
    struct Value {
        bool isObject = false;
        string leaf;       // a leaf's text
        Entries children;  // an object's entries
    };

    static bool isSpace(char c) { return c == ' ' || c == '\t' || c == '\n' || c == '\r'; }

    // Reads the object into nested lists of (key, value) pairs; a leaf value is its text.
    static shared_ptr<Value> parse(const string& text) {
        shared_ptr<Value> root;
        vector<shared_ptr<Value>> stack;
        string key;
        bool haveKey = false;
        size_t i = 0, n = text.size();
        while (i < n) {
            char c = text[i];
            if (c == '{') {
                auto child = make_shared<Value>();
                child->isObject = true;
                if (stack.empty()) root = child;
                else stack.back()->children.push_back({key, child});
                stack.push_back(child);
                haveKey = false;
                i++;
            } else if (c == '}') {
                stack.pop_back();
                i++;
            } else if (isSpace(c) || c == ',' || c == ':') {
                i++;
            } else {
                size_t j = i + 1;
                if (c == '"') {
                    j = text.find('"', i + 1) + 1;
                } else {
                    while (j < n && !isSpace(text[j]) && text[j] != ',' && text[j] != '}') j++;
                }
                if (!haveKey) {
                    key = text.substr(i + 1, j - i - 2);
                    haveKey = true;
                } else {
                    auto leaf = make_shared<Value>();
                    leaf->leaf = text.substr(i, j - i);
                    stack.back()->children.push_back({key, leaf});
                    haveKey = false;
                }
                i = j;
            }
        }
        return root;
    }

    static bool anyObject(const Entries& entries) {
        for (const auto& [k, v] : entries)
            if (v->isObject) return true;
        return false;
    }

public:
    vector<string> flattenObject(string text) {
        Entries entries = parse(text)->children;
        // Each pass opens every object one level, until no object is left.
        while (anyObject(entries)) {
            Entries opened;
            for (auto& [k, v] : entries) {
                if (v->isObject) {
                    for (const auto& [ck, cv] : v->children) opened.push_back({k + "." + ck, cv});
                } else {
                    opened.push_back({std::move(k), v});
                }
            }
            entries = std::move(opened);
        }
        vector<string> out;
        for (const auto& [k, v] : entries) out.push_back(k + "=" + v->leaf);
        return out;
    }
};
