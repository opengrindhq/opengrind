#include <algorithm>
#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestWindowString(string s) {
        int n = s.size();
        vector<vector<string>> memo(n + 1, vector<string>(n + 1));
        vector<vector<bool>> done(n + 1, vector<bool>(n + 1, false));
        function<string(int, int)> best = [&](int l, int r) -> string {
            if (l > r) return "";
            if (done[l][r + 1]) return memo[l][r + 1];
            char top = s[l];
            for (int i = l; i <= r; i++) top = max(top, s[i]);
            string result;
            for (int i = l; i <= r; i++) {
                if (s[i] != top) continue;
                string candidate = string(1, s[i]) + max(best(i + 1, r), best(l, i - 1));
                if (candidate > result) result = candidate;
            }
            done[l][r + 1] = true;
            memo[l][r + 1] = result;
            return result;
        };
        return best(0, n - 1);
    }
};
