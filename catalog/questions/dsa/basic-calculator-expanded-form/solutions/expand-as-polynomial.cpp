#include <algorithm>
#include <cctype>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> expandExpression(string expression, vector<string>& evalvars, vector<int>& evalints) {
        tokens.clear();
        size_t start = 0;
        size_t space;
        while ((space = expression.find(' ', start)) != string::npos) {
            tokens.push_back(expression.substr(start, space - start));
            start = space + 1;
        }
        tokens.push_back(expression.substr(start));
        pos = 0;
        known.clear();
        for (size_t i = 0; i < evalvars.size(); i++) known[evalvars[i]] = evalints[i];

        Poly expanded = expr();
        vector<vector<string>> keys;
        for (const auto& entry : expanded) {
            if (entry.second != 0) keys.push_back(entry.first);
        }
        sort(keys.begin(), keys.end(), [](const vector<string>& a, const vector<string>& b) {
            if (a.size() != b.size()) return a.size() > b.size();
            return a < b;
        });
        vector<string> answer;
        for (const auto& key : keys) {
            string text = to_string(expanded[key]);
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
        Poly merged;
        for (const auto& a : left) {
            for (const auto& b : right) {
                vector<string> key = a.first;
                key.insert(key.end(), b.first.begin(), b.first.end());
                sort(key.begin(), key.end());
                long long coef = a.second * b.second;
                merged[key] += coef;
            }
        }
        return merged;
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
        Poly product = factor();
        while (pos < tokens.size() && tokens[pos] == "*") {
            pos++;
            Poly multiplier = factor();
            Poly combined = multiply(product, multiplier);
            product = combined;
        }
        return product;
    }

    Poly expr() {
        Poly total = term();
        while (pos < tokens.size() && (tokens[pos] == "+" || tokens[pos] == "-")) {
            long long sign = tokens[pos] == "+" ? 1 : -1;
            pos++;
            Poly addend = term();
            for (const auto& entry : addend) total[entry.first] += sign * entry.second;
        }
        return total;
    }
};
