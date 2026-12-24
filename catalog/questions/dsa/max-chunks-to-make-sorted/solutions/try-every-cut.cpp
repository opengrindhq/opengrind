#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxChunksToSorted(vector<int>& arr) {
        int n = arr.size();
        vector<int> target = arr;
        sort(target.begin(), target.end());
        int best = 0;
        // Each bit says whether to cut after that position.
        for (int cuts = 0; cuts < (1 << (n - 1)); cuts++) {
            vector<vector<int>> pieces;
            int start = 0;
            for (int i = 0; i < n - 1; i++) {
                if (cuts >> i & 1) {
                    pieces.push_back(vector<int>(arr.begin() + start, arr.begin() + i + 1));
                    start = i + 1;
                }
            }
            pieces.push_back(vector<int>(arr.begin() + start, arr.end()));
            vector<int> joined;
            for (vector<int> piece : pieces) {
                sort(piece.begin(), piece.end());
                joined.insert(joined.end(), piece.begin(), piece.end());
            }
            if (joined == target) {
                best = max(best, (int)pieces.size());
            }
        }
        return best;
    }
};
