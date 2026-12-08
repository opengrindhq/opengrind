#include <vector>
using namespace std;

class Solution {
public:
    int countSturdyWalls(int height, int width, vector<int>& bricks) {
        const long long MOD = 1000000007LL;
        vector<int> rows;
        buildRows(0, width, bricks, 0, rows);
        vector<long long> ways(rows.size(), 1);
        for (int step = 1; step < height; step++) {
            vector<long long> next(rows.size(), 0);
            for (size_t i = 0; i < rows.size(); i++) {
                for (size_t j = 0; j < rows.size(); j++) {
                    if ((rows[i] & rows[j]) == 0) {
                        next[i] = (next[i] + ways[j]) % MOD;
                    }
                }
            }
            ways = next;
        }
        long long total = 0;
        for (long long w : ways) {
            total = (total + w) % MOD;
        }
        return (int)total;
    }

private:
    void buildRows(int pos, int width, const vector<int>& bricks, int gaps, vector<int>& rows) {
        if (pos == width) {
            rows.push_back(gaps);
            return;
        }
        for (int brick : bricks) {
            int nxt = pos + brick;
            if (nxt > width) continue;
            int gapBit = nxt < width ? (1 << nxt) : 0;
            buildRows(nxt, width, bricks, gaps | gapBit, rows);
        }
    }
};
