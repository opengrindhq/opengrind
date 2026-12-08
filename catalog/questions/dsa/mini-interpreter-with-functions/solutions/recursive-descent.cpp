#include <cctype>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
    struct Fn {
        vector<string> params;
        vector<string> body;
    };
    typedef map<string, long long> Env;
    typedef map<string, Fn> Fns;

    static vector<string> tokenize(const string& line) {
        vector<string> out;
        size_t i = 0;
        while (i < line.size()) {
            char c = line[i];
            if (c == ' ') {
                i++;
                continue;
            }
            size_t j = i + 1;
            if (isdigit((unsigned char)c)) {
                while (j < line.size() && isdigit((unsigned char)line[j])) j++;
            } else if (isalpha((unsigned char)c)) {
                while (j < line.size() && isalpha((unsigned char)line[j])) j++;
            }
            out.push_back(line.substr(i, j - i));
            i = j;
        }
        return out;
    }

    class Parser {
        const vector<string>& tokens;
        const Env& env;
        const Fns& fns;
        size_t pos = 0;

    public:
        Parser(const vector<string>& t, const Env& e, const Fns& f) : tokens(t), env(e), fns(f) {}

        string peek() const { return pos < tokens.size() ? tokens[pos] : string(); }
        string take() { return tokens[pos++]; }

        long long expr() {
            long long value = term();
            while (peek() == "+" || peek() == "-") {
                string op = take();
                long long right = term();
                value = op == "+" ? value + right : value - right;
            }
            return value;
        }

        long long term() {
            long long value = factor();
            while (peek() == "*") {
                take();
                value = value * factor();
            }
            return value;
        }

        long long factor() {
            string tok = take();
            if (tok == "-") return -factor();
            if (tok == "(") {
                long long value = expr();
                take();
                return value;
            }
            if (isdigit((unsigned char)tok[0])) return stoll(tok);
            if (peek() != "(") return env.at(tok);
            take();
            vector<long long> args;
            if (peek() != ")") {
                args.push_back(expr());
                while (peek() == ",") {
                    take();
                    args.push_back(expr());
                }
            }
            take();
            const Fn& fn = fns.at(tok);
            Env local;
            for (size_t i = 0; i < fn.params.size(); i++) local[fn.params[i]] = args[i];
            return Parser(fn.body, local, fns).expr();
        }
    };

public:
    int runProgram(vector<string>& lines) {
        Fns fns;
        for (size_t k = 0; k + 1 < lines.size(); k++) {
            vector<string> t = tokenize(lines[k]);
            Fn fn;
            size_t i = 3;
            while (t[i] != ")") {
                if (t[i] != ",") fn.params.push_back(t[i]);
                i++;
            }
            fn.body.assign(t.begin() + i + 2, t.end());
            fns[t[1]] = fn;
        }
        vector<string> last = tokenize(lines.back());
        Env none;
        return (int)Parser(last, none, fns).expr();
    }
};
