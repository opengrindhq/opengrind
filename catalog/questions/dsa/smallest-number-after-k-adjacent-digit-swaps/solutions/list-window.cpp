#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string minInteger(string num, int k) {
        string digits = num;
        int n = digits.size();
        for (int i = 0; i < n; i++) {
            // Any digit within k places ahead of position i can be brought to i.
            int end = min((long long)n, (long long)i + k + 1);
            int j = i;
            for (int t = i + 1; t < end; t++) {
                if (digits[t] < digits[j]) {
                    j = t;
                }
            }
            char smallest = digits[j];
            int cost = j - i;
            digits.erase(j, 1);
            digits.insert(digits.begin() + i, smallest);
            k -= cost;
            if (k == 0) {
                break;
            }
        }
        return digits;
    }
};
