#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> maxNumOfSubstrings(string s) {
        int n = s.size();
        vector<int> first(26, -1), last(26, -1);
        for (int i = 0; i < n; i++) {
            int c = s[i] - 'a';
            if (first[c] < 0) first[c] = i;
            last[c] = i;
        }
        // Each letter gives one candidate: the smallest good substring that starts at its first occurrence.
        vector<pair<int, int>> spans;  // (right, left)
        for (int c = 0; c < 26; c++) {
            if (first[c] < 0) continue;
            int left = first[c], right = last[c];
            bool widened = true;
            for (int j = left; j <= right; j++) {
                int inner = s[j] - 'a';
                if (first[inner] < left) {
                    widened = false;
                    break;
                }
                right = max(right, last[inner]);
            }
            if (widened) spans.push_back({right, left});
        }
        sort(spans.begin(), spans.end());
        int m = spans.size();
        vector<int> rights(m);
        for (int i = 0; i < m; i++) rights[i] = spans[i].first;
        // best state k uses only the first k spans: its count, total length and the chosen spans.
        vector<int> count(m + 1, 0);
        vector<long long> total(m + 1, 0);
        vector<vector<int>> chosen(m + 1);
        for (int i = 1; i <= m; i++) {
            int r = spans[i - 1].first, l = spans[i - 1].second;
            int p = lower_bound(rights.begin(), rights.end(), l) - rights.begin();
            int candCount = count[p] + 1;
            long long candTotal = total[p] + (r - l + 1);
            if (candCount > count[i - 1] || (candCount == count[i - 1] && candTotal < total[i - 1])) {
                count[i] = candCount;
                total[i] = candTotal;
                chosen[i] = chosen[p];
                chosen[i].push_back(i - 1);
            } else {
                count[i] = count[i - 1];
                total[i] = total[i - 1];
                chosen[i] = chosen[i - 1];
            }
        }
        vector<string> result;
        for (int k : chosen[m]) {
            int r = spans[k].first, l = spans[k].second;
            result.push_back(s.substr(l, r - l + 1));
        }
        return result;
    }
};
