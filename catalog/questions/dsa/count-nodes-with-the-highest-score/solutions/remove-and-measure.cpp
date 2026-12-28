#include <vector>
using namespace std;

class Solution {
public:
    int countHighestScoreNodes(vector<int>& parents) {
        int n = parents.size();
        vector<vector<int>> neighbours(n);
        for (int i = 1; i < n; i++) {
            neighbours[i].push_back(parents[i]);
            neighbours[parents[i]].push_back(i);
        }
        long long best = 0;
        int count = 0;
        for (int removed = 0; removed < n; removed++) {
            long long score = 1;
            vector<int> sizes;
            // The piece each node is in: 0 until a walk reaches it, -1 for the removed node.
            vector<int> piece(n, 0);
            piece[removed] = -1;
            // Each neighbour of the removed node starts its own piece; the pieces never meet in a tree.
            for (int start : neighbours[removed]) {
                int number = sizes.size() + 1;
                vector<int> group = {start};
                for (size_t k = 0; k < group.size(); k++) {
                    int x = group[k];
                    piece[x] = number;
                    for (int y : neighbours[x])
                        if (piece[y] == 0) group.push_back(y);
                }
                sizes.push_back(group.size());
                score *= group.size();
            }
            if (score > best) {
                best = score;
                count = 1;
            } else if (score == best) {
                count++;
            }
        }
        return count;
    }
};
