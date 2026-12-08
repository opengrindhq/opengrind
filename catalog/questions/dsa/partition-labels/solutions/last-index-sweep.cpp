#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> partitionLabels(string s) {
        vector<int> last(26, 0);
        for (int i = 0; i < (int)s.size(); i++) {
            last[s[i] - 'a'] = i;
        }
        vector<int> sizes;
        int start = 0, reach = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            reach = max(reach, last[s[i] - 'a']);
            if (i == reach) {
                sizes.push_back(i - start + 1);
                start = i + 1;
            }
        }
        return sizes;
    }
};
