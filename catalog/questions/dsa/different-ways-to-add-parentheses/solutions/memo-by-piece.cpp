#include <algorithm>
#include <cctype>
#include <functional>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> diffWaysToCompute(string expression) {
        // The answer for each piece, keyed by where the piece starts and ends in the expression.
        map<pair<int, int>, vector<int>> memo;
        function<vector<int>(int, int)> ways = [&](int lo, int hi) -> vector<int> {
            auto key = make_pair(lo, hi);
            auto found = memo.find(key);
            if (found != memo.end()) return found->second;
            string piece = expression.substr(lo, hi - lo);
            vector<int> results;
            if (all_of(piece.begin(), piece.end(), [](char c) { return isdigit((unsigned char)c) != 0; })) {
                results.push_back(stoi(piece));
            } else {
                for (int i = lo; i < hi; i++) {
                    char ch = expression[i];
                    if (ch != '+' && ch != '-' && ch != '*') continue;
                    vector<int> lefts = ways(lo, i);
                    vector<int> rights = ways(i + 1, hi);
                    for (int a : lefts) {
                        for (int b : rights) {
                            if (ch == '+') results.push_back(a + b);
                            else if (ch == '-') results.push_back(a - b);
                            else results.push_back(a * b);
                        }
                    }
                }
            }
            memo[key] = results;
            return results;
        };
        return ways(0, (int)expression.size());
    }
};
