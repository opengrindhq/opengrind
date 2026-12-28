#include <string>
using namespace std;

class Solution {
public:
    string smallestStable(string digits, int k) {
        int n = digits.size();
        // The answer can't start with 0, so the smallest prefix is a 1 followed by zeros.
        // It can have more digits than any built-in integer holds, so keep it as text.
        string prefix = "1" + string(k - 1, '0');
        while (true) {
            string repeated;
            for (int i = 0; i < n; i++) repeated += prefix[i % k];
            if (repeated >= digits) return repeated;
            // Add one, as on paper. A prefix of all nines has already returned, so a digit below 9 is always found.
            int j = k - 1;
            while (prefix[j] == '9') {
                prefix[j] = '0';
                j--;
            }
            prefix[j]++;
        }
    }
};
