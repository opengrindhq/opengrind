#include <string>
using namespace std;

class Solution {
public:
    bool canConvertWithin(const string& a, const string& b, int k) {
        int mismatches = 0;
        for (size_t i = 0; i < a.size(); i++) {
            if (a[i] != b[i]) mismatches++;
        }
        return mismatches <= k;
    }
};
