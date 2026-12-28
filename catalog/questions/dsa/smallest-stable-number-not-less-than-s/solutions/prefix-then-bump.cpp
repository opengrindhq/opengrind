#include <string>
using namespace std;

class Solution {
public:
    string smallestStable(string digits, int k) {
        int n = digits.size();
        string prefix = digits.substr(0, k);
        string repeated;
        for (int i = 0; i < n; i++) repeated += prefix[i % k];
        // The first position where the two strings differ decides which is larger.
        int at = 0;
        while (at < n && repeated[at] == digits[at]) at++;
        bool smaller = at < n && repeated[at] < digits[at];
        if (!smaller) return repeated;
        // Add one to the prefix: each 9 at its end turns into 0 and carries to the left.
        int j = k - 1;
        while (prefix[j] == '9') {
            prefix[j] = '0';
            j--;
        }
        prefix[j]++;
        for (int i = 0; i < n; i++) repeated[i] = prefix[i % k];
        return repeated;
    }
};
