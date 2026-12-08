#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> checkLeapYears(vector<int>& years) {
        vector<string> out;
        for (int y : years) {
            bool leap = y % 400 == 0 || (y % 4 == 0 && y % 100 != 0);
            out.push_back(leap ? "Yes" : "No");
        }
        return out;
    }
};
