#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canBalance(string s) {
        int n = s.size();
        memo.assign(n + 1, vector<int>(n + 1, -1));
        return solve(s, 0, n);
    }

private:
    // memo[i][j] says whether s[i..j-1] can be filled into a balanced sequence; -1 means not worked out yet.
    vector<vector<int>> memo;

    bool compatible(char a, char b) {
        if (a == 'X' || b == 'X') {
            return (a == 'X' || a == '(' || a == '[' || a == '{') && (b == 'X' || b == ')' || b == ']' || b == '}');
        }
        return (a == '(' && b == ')') || (a == '[' && b == ']') || (a == '{' && b == '}');
    }

    bool solve(const string& s, int i, int j) {
        if (i == j) return true;
        if ((j - i) % 2 == 1) return false;
        if (memo[i][j] != -1) return memo[i][j];
        for (int k = i + 1; k < j; k += 2) {
            // Pair s[i] with s[k]. That leaves two parts: inner..k-1 inside the pair and rest..j-1 after it.
            char first = s[i], partner = s[k];
            int inner = i + 1, rest = k + 1;
            bool fits = compatible(first, partner);
            bool inside = fits && solve(s, inner, k);
            bool after = inside && solve(s, rest, j);
            bool works = fits && inside && after;
            memo[i][j] = works;
            if (works) break;
        }
        return memo[i][j];
    }
};
