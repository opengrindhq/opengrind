#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string postfixToPrefix(string expr) {
        int n = expr.size();
        vector<int> left(n, -1), right(n, -1);
        vector<int> pending;
        for (int i = 0; i < n; i++) {
            if (isalpha((unsigned char)expr[i])) {
                pending.push_back(i);
            } else {
                right[i] = pending.back();
                pending.pop_back();
                left[i] = pending.back();
                pending.pop_back();
                pending.push_back(i);
            }
        }
        string out;
        vector<int> todo = {pending.back()};
        while (!todo.empty()) {
            int v = todo.back();
            todo.pop_back();
            out += expr[v];
            if (right[v] != -1) todo.push_back(right[v]);
            if (left[v] != -1) todo.push_back(left[v]);
        }
        return out;
    }
};
