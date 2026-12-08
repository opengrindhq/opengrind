#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string multisetCheck(string a, string b, string c) {
        vector<int> counts(26, 0);
        string all = a + b;
        for (size_t i = 0; i < all.size(); i++) {
            counts[all[i] - 'A']++;
        }
        for (size_t i = 0; i < c.size(); i++) {
            counts[c[i] - 'A']--;
        }
        for (size_t i = 0; i < counts.size(); i++) {
            if (counts[i] != 0) {
                return "NO";
            }
        }
        return "YES";
    }
};
