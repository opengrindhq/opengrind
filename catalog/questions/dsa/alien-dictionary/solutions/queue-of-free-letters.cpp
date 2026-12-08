#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string alienOrder(vector<string>& words, int k) {
        vector<vector<bool>> has(k, vector<bool>(k, false));
        vector<int> indeg(k, 0);
        for (size_t w = 0; w + 1 < words.size(); w++) {
            const string& a = words[w];
            const string& b = words[w + 1];
            bool differs = false;
            for (size_t i = 0; i < a.size() && i < b.size(); i++) {
                if (a[i] != b[i]) {
                    int u = a[i] - 'a', v = b[i] - 'a';
                    if (!has[u][v]) {
                        has[u][v] = true;
                        indeg[v]++;
                    }
                    differs = true;
                    break;
                }
            }
            if (!differs && a.size() > b.size()) {
                return "";
            }
        }
        vector<int> ready;
        for (int c = 0; c < k; c++) {
            if (indeg[c] == 0) ready.push_back(c);
        }
        string out;
        while (!ready.empty()) {
            int c = ready.back();
            ready.pop_back();
            out.push_back('a' + c);
            for (int d = 0; d < k; d++) {
                if (has[c][d] && --indeg[d] == 0) {
                    ready.push_back(d);
                }
            }
        }
        return (int)out.size() == k ? out : "";
    }
};
