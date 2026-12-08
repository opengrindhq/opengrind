#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string encodeString(string s) {
        int n = s.size();
        vector<vector<string>> memo(n + 1, vector<string>(n + 1));
        vector<vector<bool>> done(n + 1, vector<bool>(n + 1, false));
        function<string(int, int)> best = [&](int i, int j) -> string {
            if (done[i][j]) return memo[i][j];
            string sub = s.substr(i, j - i);
            string result = sub;
            for (int k = i + 1; k < j; k++) {
                string cand = best(i, k) + best(k, j);
                if (cand.size() < result.size()) result = cand;
            }
            int length = j - i;
            int p = (int)(sub + sub).find(sub, 1);
            if (p < length) {
                string cand = to_string(length / p) + "[" + best(i, i + p) + "]";
                if (cand.size() < result.size()) result = cand;
            }
            done[i][j] = true;
            memo[i][j] = result;
            return result;
        };
        return best(0, n);
    }
};
