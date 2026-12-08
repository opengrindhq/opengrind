#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestValidIndices(string word1, string word2) {
        int n = word1.size(), m = word2.size();
        vector<int> latest(m + 1, -1);
        latest[m] = n;
        int pos = n;
        for (int j = m - 1; j >= 0; j--) {
            pos--;
            while (pos >= 0 && word1[pos] != word2[j]) pos--;
            if (pos < 0) break;
            latest[j] = pos;
        }
        vector<int> seq;
        int j = 0;
        bool changed = false;
        for (int i = 0; i < n && j < m; i++) {
            if (word1[i] == word2[j]) {
                seq.push_back(i);
                j++;
            } else if (!changed && latest[j + 1] > i) {
                seq.push_back(i);
                j++;
                changed = true;
            }
        }
        return j == m ? seq : vector<int>();
    }
};
