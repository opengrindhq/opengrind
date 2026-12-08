#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minTimeToRestore(string word, int k) {
        int n = word.size();
        vector<int> fail(n, 0);
        for (int i = 1; i < n; i++) {
            int j = fail[i - 1];
            while (j > 0 && word[i] != word[j]) j = fail[j - 1];
            if (word[i] == word[j]) j++;
            fail[i] = j;
        }
        int overlap = fail[n - 1];
        while (overlap > 0) {
            if ((n - overlap) % k == 0) return (n - overlap) / k;
            overlap = fail[overlap - 1];
        }
        return (n + k - 1) / k;
    }
};
