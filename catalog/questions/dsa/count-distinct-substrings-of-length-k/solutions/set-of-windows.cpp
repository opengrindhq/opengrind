#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countDistinctSubstrings(string password, int k) {
        unordered_set<string> seen;
        for (int i = 0; i + k <= (int)password.size(); i++) {
            string piece = password.substr(i, k);
            seen.insert(piece);
        }
        return (int)seen.size();
    }
};
