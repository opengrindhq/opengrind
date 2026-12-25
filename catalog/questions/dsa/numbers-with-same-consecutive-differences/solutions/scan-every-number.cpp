#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numsSameConsecDiff(int n, int k) {
        vector<int> found;
        int first = 1;
        for (int i = 1; i < n; i++) first *= 10;
        // first * 10 fits in an int only up to n = 9, which is the largest n.
        for (int value = first; value < first * 10; value++) {
            string digits = to_string(value);
            bool fits = true;
            for (int i = 1; i < n && fits; i++) {
                fits = abs(digits[i] - digits[i - 1]) == k;
            }
            if (fits) found.push_back(value);
        }
        return found;
    }
};
