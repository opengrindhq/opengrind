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
        const Fns& functions;
        size_t pos = 0;

    public:
        Parser(const vector<string>& t, const Env& e, const Fns& f) : tokens(t), env(e), functions(f) {}

        string peek() const { return pos < tokens.size() ? tokens[pos] : string(); }
        string take() { return tokens[pos++]; }

        long long expr() {
            long long total = term();
            while (peek() == "+" || peek() == "-") {
                string op = take();
                long long right = term();
                total = op == "+" ? total + right : total - right;
            }
            return total;
        }

        long long term() {
            long long product = factor();
            while (peek() == "*") {
                take();
                long long by = factor();
                product = product * by;
            }
            return product;
        }

        long long factor() {
            string tok = take();
            if (tok == "-") return -factor();
            if (tok == "(") {
                long long inside = expr();
                take();
                return inside;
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
            return call(tok, args);
        }

        long long call(const string& name, const vector<long long>& args) {
            const Fn& fn = functions.at(name);
            Env local;
            for (size_t i = 0; i < fn.params.size(); i++) local[fn.params[i]] = args[i];
            long long result = Parser(fn.body, local, functions).expr();
            return result;
        }
    };

    static Fns readDefinitions(const vector<string>& lines) {
        Fns table;
        for (const string& line : lines) {
            vector<string> tokens = tokenize(line);
            Fn fn;
            size_t i = 3;
            while (tokens[i] != ")") {
                if (tokens[i] != ",") fn.params.push_back(tokens[i]);
                i++;
            }
            fn.body.assign(tokens.begin() + i + 2, tokens.end());
            table[tokens[1]] = fn;
        }
        return table;
    }

public:
    int runProgram(vector<string>& lines) {
        Fns functions = readDefinitions(vector<string>(lines.begin(), lines.end() - 1));
        vector<string> last = tokenize(lines.back());
        Env none;
        Parser mainParser(last, none, functions);
        long long answer = mainParser.expr();
        return (int)answer;
    }
};
