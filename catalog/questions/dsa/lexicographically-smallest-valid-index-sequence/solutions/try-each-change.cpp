#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestValidIndices(string word1, string word2) {
        int n = word1.size(), m = word2.size();
        vector<int> best;
        for (int free = 0; free < m; free++) {
            // word2[free] may take any letter; every other letter must match exactly.
            vector<int> picks;
            for (int i = 0; i < n; i++) {
                int j = picks.size();
                if (j < m && (j == free || word1[i] == word2[j])) picks.push_back(i);
            }
            if ((int)picks.size() == m && (best.empty() || picks < best)) best = picks;
        }
        return best;
    }
};
