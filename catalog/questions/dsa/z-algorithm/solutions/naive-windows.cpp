#include <string>
using namespace std;

class Solution {
public:
    int countOccurrences(string text, string pattern) {
        int n = text.size(), m = pattern.size();
        int count = 0;
        for (int start = 0; start + m <= n; start++) {
            int k = 0;
            while (k < m && text[start + k] == pattern[k]) k++;
            if (k == m) count++;
        }
        return count;
    }
};
