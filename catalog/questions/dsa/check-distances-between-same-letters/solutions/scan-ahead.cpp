#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkDistances(string s, vector<int>& distance) {
        for (int i = 0; i < (int)s.size(); i++) {
            int between = 0;
            int j = i + 1;
            while (j < (int)s.size() && s[j] != s[i]) {
                between++;
                j++;
            }
            int asked = distance[s[i] - 'a'];
            if (j < (int)s.size() && between != asked) {
                return false;
            }
        }
        return true;
    }
};
