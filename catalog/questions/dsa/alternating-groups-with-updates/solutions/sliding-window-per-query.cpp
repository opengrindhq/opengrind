#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numberOfAlternatingGroups(vector<int>& colors, vector<vector<int>>& queries) {
        int n = colors.size();
        vector<int> col = colors;
        vector<int> differs(n);
        vector<int> answers;
        for (auto& q : queries) {
            if (q[0] == 2) {
                col[q[1]] = q[2];
                continue;
            }
            int size = q[1];
            // differs[p] is 1 when tile p and the tile after it have different colours.
            for (int p = 0; p < n; p++) differs[p] = col[p] != col[(p + 1) % n];
            // A group of `size` tiles starting at `start` alternates when its size - 1 pairs all differ.
            int window = 0;
            for (int t = 0; t < size - 1; t++) window += differs[t];
            int count = 0;
            for (int start = 0; start < n; start++) {
                if (window == size - 1) count++;
                window += differs[(start + size - 1) % n] - differs[start];
            }
            answers.push_back(count);
        }
        return answers;
    }
};
