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
        // Each letter gives at most one candidate: the smallest good substring that starts at its first occurrence.
        vector<pair<int, int>> spans;  // (right, left)
        for (int c = 0; c < 26; c++) {
            if (first[c] < 0) continue;
            int left = first[c], right = last[c];
            bool closed = true;
            for (int j = left; j <= right; j++) {
                int inner = s[j] - 'a';
                if (first[inner] < left) {
                    closed = false;
                    break;
                }
                right = max(right, last[inner]);
            }
            if (closed) spans.push_back({right, left});
        }
        sort(spans.begin(), spans.end());
        int m = spans.size();
        vector<int> rights(m);
        for (int i = 0; i < m; i++) rights[i] = spans[i].first;
        // State k uses only the first k spans: its count, total length and the chosen spans.
        vector<int> count(m + 1, 0);
        vector<long long> total(m + 1, 0);
        vector<vector<int>> chosen(m + 1);
        for (int i = 1; i <= m; i++) {
            int right = spans[i - 1].first, left = spans[i - 1].second;
            // The number of spans that end before this one starts.
            int fits = lower_bound(rights.begin(), rights.end(), left) - rights.begin();
            int length = right - left + 1;
            int candCount = count[fits] + 1;
            long long candTotal = total[fits] + length;
            if (candCount > count[i - 1] || (candCount == count[i - 1] && candTotal < total[i - 1])) {
                count[i] = candCount;
                total[i] = candTotal;
                chosen[i] = chosen[fits];
                chosen[i].push_back(i - 1);
            } else {
                count[i] = count[i - 1];
                total[i] = total[i - 1];
                chosen[i] = chosen[i - 1];
            }
        }
        vector<string> result;
        for (int k : chosen[m]) {
            int right = spans[k].first, left = spans[k].second;
            result.push_back(s.substr(left, right - left + 1));
        }
        return result;
    }
};
