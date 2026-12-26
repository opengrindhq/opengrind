#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string multisetCheck(string a, string b, string c) {
        vector<int> counts(26, 0); // one count for each letter, A to Z
        string all = a + b;
        for (size_t i = 0; i < all.size(); i++) {
            int slot = all[i] - 'A';
            counts[slot]++; // c must use one more of this letter
        }
        for (size_t i = 0; i < c.size(); i++) {
            int slot = c[i] - 'A';
            counts[slot]--; // c uses one of this letter
        }
        for (size_t i = 0; i < counts.size(); i++) {
            if (counts[i] != 0) {
                return "NO";
            }
        }
        return "YES";
    }
};
