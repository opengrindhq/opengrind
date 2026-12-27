#include <cctype>
#include <map>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int evaluate(string expression) {
        string spaced;
        for (char c : expression) {
            if (c == '(' || c == ')') {
                spaced += ' ';
                spaced += c;
                spaced += ' ';
            } else {
                spaced += c;
            }
        }
        tokens.clear();
        istringstream in(spaced);
        string token;
        while (in >> token) {
            tokens.push_back(token);
        }
        pos = 0;
        vector<map<string, int>> scopes;
        return parse(scopes);
    }

private:
    vector<string> tokens;
    size_t pos = 0;

    // Checks the newest table first, so the nearest let wins.
    int lookup(const string& name, const vector<map<string, int>>& scopes) {
        for (int i = (int)scopes.size() - 1; i >= 0; i--) {
            const map<string, int>& table = scopes[i];
            auto found = table.find(name);
            if (found != table.end()) {
                return found->second;
            }
        }
        return 0;
    }

    // Reads exactly one expression, starting at pos, and returns its value.
    int parse(vector<map<string, int>>& scopes) {
        string token = tokens[pos++];
        if (token != "(") {
            if (isalpha((unsigned char)token[0])) {
                return lookup(token, scopes);
            }
            return stoi(token);
        }
        string op = tokens[pos++];
        if (op == "let") {
            vector<map<string, int>> inner = scopes;
            inner.push_back(map<string, int>());
            size_t own = inner.size() - 1;
            // A name followed by something other than the closing parenthesis starts a pair.
            while (isalpha((unsigned char)tokens[pos][0]) && tokens[pos + 1] != ")") {
                string name = tokens[pos++];
                int value = parse(inner);
                inner[own][name] = value;
            }
            int body = parse(inner);
            pos++;
            return body;
        }
        int left = parse(scopes);
        int right = parse(scopes);
        int result = op == "add" ? left + right : left * right;
        pos++;
        return result;
    }
};
