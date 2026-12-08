#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getNoZeroIntegers(int n) {
        auto zeroFree = [](int x) { return to_string(x).find('0') == string::npos; };
        for (int a = 1; a < n; a++) {
            int b = n - a;
            if (zeroFree(a) && zeroFree(b)) return {a, b};
        }
        // Unreachable for the constraints: every n in range has a zero-free split.
        return {0, 0};
    }
};
