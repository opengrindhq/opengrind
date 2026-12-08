#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSpecialPalindromes(string s) {
        vector<char> chars;
        vector<int> lens;
        for (char c : s) {
            if (!chars.empty() && chars.back() == c) {
                lens.back()++;
            } else {
                chars.push_back(c);
                lens.push_back(1);
            }
        }
        int total = 0;
        int m = chars.size();
        for (int n : lens) total += n * (n - 1) / 2;
        for (int j = 1; j + 1 < m; j++) {
            if (lens[j] == 1 && chars[j - 1] == chars[j + 1]) {
                total += min(lens[j - 1], lens[j + 1]);
            }
        }
        return total;
    }
};
