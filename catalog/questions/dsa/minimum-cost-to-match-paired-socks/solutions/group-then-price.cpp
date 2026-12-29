#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int minRepaintCost(vector<int>& colors, vector<int>& costs, vector<vector<int>>& pairs) {
        int n = colors.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (auto& p : pairs) {
            int ra = find(p[0]), rb = find(p[1]);
            if (ra != rb) parent[ra] = rb;
        }
        // groups[root]: color -> what keeping that color saves. Empty when the sock is not a root.
        vector<map<int, long long>> groups(n);
        for (int i = 0; i < n; i++) {
            int root = find(i);
            int color = colors[i];
            auto& tally = groups[root];
            long long saved = tally[color] + costs[i];
            tally[color] = saved;
        }
        long long total = 0;
        for (auto& savings : groups) {
            long long whole = 0, kept = 0;
            for (auto& [color, saved] : savings) {
                whole += saved;
                kept = max(kept, saved);
            }
            long long repaint = whole - kept;
            total += repaint;
        }
        return (int)total;
    }
};
