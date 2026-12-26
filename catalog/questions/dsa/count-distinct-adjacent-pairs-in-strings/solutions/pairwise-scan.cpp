#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countAdjacentPairs(vector<string>& strings) {
        vector<int> out;
        for (const string& s : strings) {
            int count = 0;
            for (size_t i = 0; i + 1 < s.size(); i++) {
                bool repeat = false;
                for (size_t j = 0; j < i; j++) {
                    if (s[j] == s[i] && s[j + 1] == s[i + 1]) {
                        repeat = true;
                        break;
                    }
                }
                if (!repeat) {
                    count++;
                }
            }
            out.push_back(count);
        }
        return out;
    }
};
