#include <string>
#include <vector>
using namespace std;

class Solution {
    int n;
    vector<int> openBlocks;  // block c of the top row is c, block c of the bottom row is n + c

    int countGroups(int closed) {
        vector<bool> left(2 * n, false);  // open blocks in no group yet
        for (int block : openBlocks) left[block] = block != closed;
        int groups = 0;
        for (int block : openBlocks) {
            if (!left[block]) continue;
            left[block] = false;
            vector<int> group = {block};
            for (size_t i = 0; i < group.size(); i++) {  // group grows as it is read
                int v = group[i];
                int c = v % n;
                int near[3] = {v < n ? v + n : v - n, c > 0 ? v - 1 : v, c < n - 1 ? v + 1 : v};
                for (int w : near) {
                    if (left[w]) {
                        left[w] = false;
                        group.push_back(w);
                    }
                }
            }
            groups++;
        }
        return groups;
    }

public:
    int criticalBlocks(string top, string bottom) {
        n = top.size();
        openBlocks.clear();
        for (int c = 0; c < n; c++) if (top[c] == '.') openBlocks.push_back(c);
        for (int c = 0; c < n; c++) if (bottom[c] == '.') openBlocks.push_back(n + c);
        int count = 0;
        for (int block : openBlocks) {
            int groups = countGroups(block);
            if (groups == 3) count++;
        }
        return count;
    }
};
