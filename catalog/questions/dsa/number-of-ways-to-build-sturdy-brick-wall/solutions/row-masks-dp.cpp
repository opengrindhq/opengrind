#include <vector>
using namespace std;

class Solution {
public:
    int countSturdyWalls(int height, int width, vector<int>& bricks) {
        const long long MOD = 1000000007LL;
        // One number for each way to fill a row: bit p is set when two bricks meet p units from the left.
        vector<int> rows;
        build(0, 0, width, bricks, rows);
        int n = rows.size();
        // ways[i] counts the sturdy walls of the current height whose top row is rows[i].
        vector<long long> ways(n, 1);
        for (int tall = 2; tall <= height; tall++) {
            vector<long long> taller(n, 0);
            for (int top = 0; top < n; top++) {
                long long count = 0;
                for (int under = 0; under < n; under++) {
                    // The rows that share no joint with this one may lie right under it.
                    if ((rows[under] & rows[top]) == 0) {
                        count = (count + ways[under]) % MOD;
                    }
                }
                taller[top] = count;
            }
            ways = taller;
        }
        long long total = 0;
        for (long long w : ways) {
            total = (total + w) % MOD;
        }
        return (int)total;
    }

private:
    void build(int pos, int joints, int width, const vector<int>& bricks, vector<int>& rows) {
        if (pos == width) {
            rows.push_back(joints);
            return;
        }
        for (int brick : bricks) {
            int nxt = pos + brick;
            if (nxt <= width) {
                // The right end of the row is not a joint.
                int jointBit = nxt < width ? (1 << nxt) : 0;
                build(nxt, joints | jointBit, width, bricks, rows);
            }
        }
    }
};
