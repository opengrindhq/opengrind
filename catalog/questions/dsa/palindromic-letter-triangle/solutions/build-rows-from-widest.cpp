#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> palindromicTriangle(int n) {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        vector<string> rows;
        for (int k = 0; k < n; k++) {
            string half = letters.substr(0, n - k);
            string mirror(half.rbegin(), half.rend());
            rows.push_back(half + mirror);
        }
        return rows;
    }
};
