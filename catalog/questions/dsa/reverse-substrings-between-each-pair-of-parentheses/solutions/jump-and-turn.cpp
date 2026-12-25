#include <stack>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reverseParentheses(string s) {
        int n = s.size();
        vector<int> partner(n, 0);
        stack<int> opened;
        for (int i = 0; i < n; i++) {
            if (s[i] == '(') {
                opened.push(i);
            } else if (s[i] == ')') {
                int j = opened.top();
                opened.pop();
                partner[i] = j;
                partner[j] = i;
            }
        }
        string out;
        int i = 0, step = 1;
        while (i < n) {
            if (s[i] == '(' || s[i] == ')') {
                int mate = partner[i];
                i = mate;
                step = -step;
            } else {
                out.push_back(s[i]);
            }
            i += step;
        }
        return out;
    }
};
