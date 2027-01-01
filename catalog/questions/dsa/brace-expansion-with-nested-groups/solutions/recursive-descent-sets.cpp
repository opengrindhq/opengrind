#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
    const string* expr;
    size_t pos;

    set<string> parseUnion() {
        set<string> options = parseProduct();
        while (pos < expr->size() && (*expr)[pos] == ',') {
            pos++;
            set<string> more = parseProduct();
            options.insert(more.begin(), more.end());
        }
        return options;
    }

    set<string> parseProduct() {
        set<string> words = {""};
        while (pos < expr->size() && (*expr)[pos] != ',' && (*expr)[pos] != '}') {
            set<string> atom;
            if ((*expr)[pos] == '{') {
                pos++;
                atom = parseUnion();
                pos++;  // the closing brace
            } else {
                atom.insert(string(1, (*expr)[pos]));
                pos++;
            }
            set<string> joined;
            for (const string& a : words)
                for (const string& b : atom) joined.insert(a + b);
            words = joined;
        }
        return words;
    }

public:
    vector<string> expandBraces(string expression) {
        expr = &expression;
        pos = 0;
        set<string> result = parseUnion();
        return vector<string>(result.begin(), result.end());
    }
};
