#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minStartingIndex(string s, string pattern) {
        int n = s.size(), m = pattern.size();
        string line = pattern + "#" + s;
        int size = line.size();
        vector<int> z(size, 0);
        int left = 0, right = 0;  // the box: the match found so far that reaches furthest right
        for (int i = 1; i < size; i++) {
            int known = 0;
            if (i < right) {
                int twin = i - left;  // the same place in the front of line
                int room = right - i;  // letters left in the box
                known = min(room, z[twin]);
            }
            z[i] = known;
            while (i + z[i] < size && line[z[i]] == line[i + z[i]]) z[i]++;
            if (i + z[i] > right) {
                left = i;
                right = i + z[i];
            }
        }
        for (int start = 0; start + m <= n; start++) {
            int front = z[m + 1 + start];  // letters that agree before the first difference
            int k = front + 1;  // forgive that one letter and read on
            while (k < m && s[start + k] == pattern[k]) k++;
            if (k >= m) return start;
        }
        return -1;
    }
};
