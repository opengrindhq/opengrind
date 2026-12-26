#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getNoZeroIntegers(int n) {
        auto zeroFree = [](const string& digits) { return digits.find('0') == string::npos; };
        for (int a = 1; a < n; a++) {
            int b = n - a;
            string aDigits = to_string(a);
            string bDigits = to_string(b);
            if (zeroFree(aDigits) && zeroFree(bDigits)) return {a, b};
        }
        // Never reached: every n from 2 up has a zero-free split.
        return {0, 0};
    }
};
