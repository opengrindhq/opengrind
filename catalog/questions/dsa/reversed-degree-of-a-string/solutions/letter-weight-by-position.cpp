#include <string>
using namespace std;

class Solution {
public:
    int reverseDegree(string s) {
        int total = 0;
        for (size_t i = 0; i < s.size(); i++) {
            int weight = 27 - (s[i] - 'a' + 1);
            total += weight * (int)(i + 1);
        }
        return total;
    }
};
