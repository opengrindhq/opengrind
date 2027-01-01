#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countDistinctKSubstrings(string s, int k) {
        int total = 0;
        for (int start = 0; start + k <= (int)s.size(); start++) {
            string window = s.substr(start, k);
            unordered_set<char> letters(window.begin(), window.end());
            if ((int)letters.size() == k) total++;
        }
        return total;
    }
};
