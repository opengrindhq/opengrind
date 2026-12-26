#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findStrobogrammatic(int n) {
        if (n == 1) return {"0", "1", "8"};
        const vector<pair<char, char>> outer = {{'1', '1'}, {'6', '9'}, {'8', '8'}, {'9', '6'}};
        vector<pair<char, char>> inner = outer;
        inner.push_back({'0', '0'});
        // Each pair fills one place from the left and its turned digit from the right.
        vector<pair<string, string>> halves = {{"", ""}};
        for (int depth = 0; depth < n / 2; depth++) {
            const vector<pair<char, char>>& options = depth == 0 ? outer : inner;
            vector<pair<string, string>> grown;
            for (const auto& [left, right] : halves)
                for (const auto& [a, b] : options)
                    grown.push_back({left + a, right + b});
            halves = grown;
        }
        const vector<string> middles = n % 2 ? vector<string>{"0", "1", "8"} : vector<string>{""};
        vector<string> result;
        for (const auto& [left, right] : halves)
            for (const string& middle : middles) {
                // right was filled from the end of the number, so it is read backwards here.
                string reversed(right.rbegin(), right.rend());
                result.push_back(left + middle + reversed);
            }
        return result;
    }
};
