#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findStrobogrammatic(int n) {
        const unordered_map<char, char> turn = {{'0', '0'}, {'1', '1'}, {'6', '9'}, {'8', '8'}, {'9', '6'}};
        vector<string> result;
        long long total = 1;
        for (int i = 0; i < n; i++) total *= 10;
        // Tries every number of up to n digits, then keeps the ones that read the same turned.
        for (long long k = 0; k < total; k++) {
            string s = to_string(k);
            s = string(n - s.size(), '0') + s;
            bool same = n == 1 || s[0] != '0';
            for (int i = 0; i < n && same; i++) {
                auto turned = turn.find(s[i]);
                same = turned != turn.end() && turned->second == s[n - 1 - i];
            }
            if (same) result.push_back(s);
        }
        return result;
    }
};
