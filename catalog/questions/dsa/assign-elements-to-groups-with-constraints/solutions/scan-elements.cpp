#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignElements(vector<int>& groups, vector<int>& elements) {
        // out[i]: -1 until an element fits group i
        vector<int> out(groups.size(), -1);
        for (int i = 0; i < (int)groups.size(); i++) {
            for (int j = 0; j < (int)elements.size(); j++) {
                int rest = groups[i] % elements[j];
                if (rest == 0) {
                    out[i] = j;
                    break;
                }
            }
        }
        return out;
    }
};
