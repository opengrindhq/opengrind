#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxActiveSectionsAfterTrade(string s, vector<vector<int>>& queries) {
        int n = s.size();
        int total = 0;
        for (char c : s) {
            if (c == '1') total++;
        }
        vector<int> starts, ends;  // the maximal blocks of ones, in order
        for (int i = 0; i < n;) {
            if (s[i] == '1') {
                int j = i;
                while (j + 1 < n && s[j + 1] == '1') j++;
                starts.push_back(i);
                ends.push_back(j);
                i = j + 1;
            } else {
                i++;
            }
        }
        int runs = starts.size();
        vector<int> zl(runs), zr(runs);  // zeros beside each block in the whole string
        for (int k = 0; k < runs; k++) {
            zl[k] = starts[k] - (k > 0 ? ends[k - 1] : -1) - 1;
            zr[k] = (k + 1 < runs ? starts[k + 1] : n) - ends[k] - 1;
        }
        vector<vector<int>> table(1, vector<int>(runs));
        for (int k = 0; k < runs; k++) table[0][k] = zl[k] + zr[k];
        for (int span = 1; 2 * span <= runs; span *= 2) {
            vector<int> cur(runs - 2 * span + 1);
            for (int k = 0; k < (int)cur.size(); k++) {
                cur[k] = max(table.back()[k], table.back()[k + span]);
            }
            table.push_back(cur);
        }
        vector<int> answers;
        for (const vector<int>& q : queries) {
            int l = q[0], r = q[1];
            int kLeft = upper_bound(starts.begin(), starts.end(), l) - starts.begin();
            int kRight = int(lower_bound(ends.begin(), ends.end(), r) - ends.begin()) - 1;
            int gain = 0;
            if (kLeft <= kRight) {
                // Only the two edge blocks can have zeros cut off by the query.
                for (int k : {kLeft, kRight}) {
                    gain = max(gain, min(zl[k], starts[k] - l) + min(zr[k], r - ends[k]));
                }
                if (kLeft + 1 <= kRight - 1) {
                    int lo = kLeft + 1, hi = kRight - 1;
                    int level = 0;
                    while ((1 << (level + 1)) <= hi - lo + 1) level++;
                    gain = max(gain, max(table[level][lo], table[level][hi - (1 << level) + 1]));
                }
            }
            answers.push_back(total + gain);
        }
        return answers;
    }
};
