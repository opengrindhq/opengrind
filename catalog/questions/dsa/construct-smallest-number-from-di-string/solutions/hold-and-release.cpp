#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestNumber(string pattern) {
        string out;
        vector<int> held;
        int n = (int)pattern.size();
        for (int i = 0; i <= n; i++) {
            held.push_back(i + 1);
            if (i == n || pattern[i] == 'I') {
                while (!held.empty()) {
                    out += char('0' + held.back());
                    held.pop_back();
                }
            }
        }
        return out;
    }
};
