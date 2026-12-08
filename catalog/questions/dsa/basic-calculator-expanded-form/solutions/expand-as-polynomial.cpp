#include <algorithm>
#include <cctype>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> expandExpression(string expression, vector<string>& evalvars, vector<int>& evalints) {
        known.clear();
        for (size_t i = 0; i < evalvars.size(); i++) known[evalvars[i]] = evalints[i];
        tokens.clear();
        size_t start = 0;
        size_t space;
        while ((space = expression.find(' ', start)) != string::npos) {
            tokens.push_back(expression.substr(start, space - start));
            start = space + 1;
        }
        tokens.push_back(expression.substr(start));
        pos = 0;

        Poly total = expr();
        vector<vector<string>> keys;
        for (const auto& entry : total) {
            if (entry.second != 0) keys.push_back(entry.first);
        }
        sort(keys.begin(), keys.end(), [](const vector<string>& a, const vector<string>& b) {
            if (a.size() != b.size()) return a.size() > b.size();
            return a < b;
        });
        vector<string> answer;
        for (const auto& key : keys) {
            string text = to_string(total[key]);
            for (const string& name : key) text += "*" + name;
            answer.push_back(text);
        }
        return answer;
    }

private:
    using Poly = map<vector<string>, long long>;
    map<string, int> known;
    vector<string> tokens;
    size_t pos = 0;

    static Poly constant(long long value) {
        Poly poly;
        poly[vector<string>()] = value;
        return poly;
    }

    static Poly multiply(const Poly& left, const Poly& right) {
        Poly product;
        for (const auto& a : left) {
            for (const auto& b : right) {
                vector<string> key = a.first;
                key.insert(key.end(), b.first.begin(), b.first.end());
                sort(key.begin(), key.end());
                product[key] += a.second * b.second;
            }
        }
        return product;
    }

    Poly factor() {
        string token = tokens[pos++];
        if (token == "(") {
            Poly inner = expr();
            pos++;  // the closing bracket
            return inner;
        }
        if (isdigit(static_cast<unsigned char>(token[0]))) return constant(stoll(token));
        auto found = known.find(token);
        if (found != known.end()) return constant(found->second);
        Poly poly;
        poly[vector<string>{token}] = 1;
        return poly;
    }

    Poly term() {
        Poly result = factor();
        while (pos < tokens.size() && tokens[pos] == "*") {
            pos++;
            result = multiply(result, factor());
        }
        return result;
    }

    Poly expr() {
        Poly result = term();
        while (pos < tokens.size() && (tokens[pos] == "+" || tokens[pos] == "-")) {
            long long sign = tokens[pos] == "+" ? 1 : -1;
            pos++;
            Poly right = term();
            for (const auto& entry : right) result[entry.first] += sign * entry.second;
        }
        return result;
    }
};
