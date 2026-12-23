#include <algorithm>
#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findAllConcatenatedWordsInADict(vector<string>& words) {
        vector<string> byLength = words;
        stable_sort(byLength.begin(), byLength.end(),
                    [](const string& a, const string& b) { return a.size() < b.size(); });
        vector<array<int, 26>> child(1);
        child[0].fill(-1);
        vector<bool> isEnd(1, false);
        vector<string> result;
        for (const string& w : byLength) {
            int n = (int)w.size();
            vector<bool> reach(n + 1, false);  // reach[i]: the first i letters split into words already in the tree
            reach[0] = true;
            for (int start = 0; start < n; start++) {
                if (!reach[start]) continue;
                int at = 0;
                for (int j = start; j < n; j++) {
                    at = child[at][w[j] - 'a'];
                    if (at == -1) break;
                    if (isEnd[at]) reach[j + 1] = true;
                }
            }
            if (reach[n]) result.push_back(w);
            int node = 0;
            for (char ch : w) {
                int c = ch - 'a';
                if (child[node][c] == -1) {
                    child[node][c] = (int)child.size();
                    array<int, 26> fresh;
                    fresh.fill(-1);
                    child.push_back(fresh);
                    isEnd.push_back(false);
                }
                node = child[node][c];
            }
            isEnd[node] = true;
        }
        return result;
    }
};
