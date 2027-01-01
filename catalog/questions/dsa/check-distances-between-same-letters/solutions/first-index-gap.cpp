#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkDistances(string s, vector<int>& distance) {
        vector<int> first(26, -1);
        for (int i = 0; i < (int)s.size(); i++) {
            int k = s[i] - 'a';
            if (first[k] == -1) {
                first[k] = i;
            } else {
                int between = i - first[k] - 1;
                int asked = distance[k];
                if (between != asked) {
                    return false;
                }
            }
        }
        return true;
    }
};
