#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> jumpingNumbers(int n) {
        vector<int> result;
        for (int x = 0; x <= n; x++) {
            string s = to_string(x);
            bool jumping = true;
            for (size_t i = 0; i + 1 < s.size(); i++) {
                if (abs(s[i] - s[i + 1]) != 1) {
                    jumping = false;
                    break;
                }
            }
            if (jumping) result.push_back(x);
        }
        return result;
    }
};
