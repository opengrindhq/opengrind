#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canBalance(string s) {
        const string options = "()[]{}";
        vector<int> spots;
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] == 'X') spots.push_back(i);
        }
        long long fills = 1;
        for (size_t i = 0; i < spots.size(); i++) fills *= 6;
        for (long long fill = 0; fill < fills; fill++) {
            // Read the fill as a number in base 6: one digit picks the bracket for each X.
            string t = s;
            long long rest = fill;
            for (int i = (int)spots.size() - 1; i >= 0; i--) {
                t[spots[i]] = options[rest % 6];
                rest /= 6;
            }
            if (balanced(t)) return true;
        }
        return false;
    }

private:
    bool balanced(const string& t) {
        string stack;
        for (char c : t) {
            if (c == '(' || c == '[' || c == '{') {
                stack.push_back(c);
                continue;
            }
            // A closer must match the last bracket still open.
            if (stack.empty()) return false;
            char opener = stack.back();
            stack.pop_back();
            char wanted = opener == '(' ? ')' : opener == '[' ? ']' : '}';
            if (wanted != c) return false;
        }
        return stack.empty();
    }
};
