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

    int lookup(const string& name, const vector<map<string, int>>& scopes) {
        for (int i = (int)scopes.size() - 1; i >= 0; i--) {
            auto found = scopes[i].find(name);
            if (found != scopes[i].end()) {
                return found->second;
            }
        }
        return 0;
    }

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
            while (isalpha((unsigned char)tokens[pos][0]) && tokens[pos + 1] != ")") {
                string name = tokens[pos++];
                int value = parse(inner);
                inner[own][name] = value;
            }
            int value = parse(inner);
            pos++;
            return value;
        }
        int left = parse(scopes);
        int right = parse(scopes);
        pos++;
        return op == "add" ? left + right : left * right;
    }
};
