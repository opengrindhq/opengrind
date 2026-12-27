#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool addressMatch(vector<vector<string>>& addresses, vector<string>& query) {
        for (const auto& address : addresses) {
            bool matches = true;
            for (int i = 0; i < 4; i++) {
                // An empty query field accepts any value.
                if (!query[i].empty() && query[i] != address[i]) {
                    matches = false;
                    break;
                }
            }
            if (matches) return true;
        }
        return false;
    }
};
