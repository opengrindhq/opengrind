#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canBalance(string s) {
        int n = s.size();
        auto compatible = [](char a, char b) {
            if (a == 'X' || b == 'X')
                return (a == 'X' || a == '(' || a == '[' || a == '{') && (b == 'X' || b == ')' || b == ']' || b == '}');
            return (a == '(' && b == ')') || (a == '[' && b == ']') || (a == '{' && b == '}');
        };
        vector<vector<int>> memo(n + 1, vector<int>(n + 1, -1));
        function<bool(int, int)> solve = [&](int i, int j) -> bool {
            if (i == j) return true;
            if ((j - i) % 2 == 1) return false;
            int &m = memo[i][j];
            if (m != -1) return m;
            m = 0;
            for (int k = i + 1; k < j && !m; k += 2) {
                if (compatible(s[i], s[k]) && solve(i + 1, k) && solve(k + 1, j)) m = 1;
            }
            return m;
        };
        return solve(0, n);
    }
};
