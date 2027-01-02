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
        int placed = 0;
        bool changed = false;
        for (int i = 0; i < n && placed < m; i++) {
            char need = word2[placed];
            // rest: the latest index where the letters after word2[placed] can start.
            int rest = latest[placed + 1];
            if (word1[i] == need) {
                seq.push_back(i);
                placed++;
            } else if (!changed && rest > i) {
                seq.push_back(i);
                placed++;
                changed = true;
            }
        }
        return placed == m ? seq : vector<int>();
    }
};
