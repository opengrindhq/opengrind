#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findOccurrences(string text, string pattern) {
        int n = text.size(), m = pattern.size();
        vector<int> found;
        for (int i = 0; i <= n - m; i++) {
            int j = 0;
            while (j < m && text[i + j] == pattern[j]) j++;
            if (j == m) found.push_back(i);
        }
        return found;
    }
};
