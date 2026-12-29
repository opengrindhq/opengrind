#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int uniqueFlavorsAfterSharing(vector<int>& candies, int k) {
        unordered_map<int, int> kept;
        for (int c : candies) kept[c]++;
        int distinct = kept.size();
        // Give away the first block, candies 0 to k - 1.
        for (int i = 0; i < k; i++) {
            int c = candies[i];
            kept[c]--;
            if (kept[c] == 0) distinct--;
        }
        int best = distinct;
        int n = candies.size();
        for (int start = 1; start <= n - k; start++) {
            // The candy just behind the block comes back.
            int back = candies[start - 1];
            if (kept[back] == 0) distinct++;
            kept[back]++;
            // The candy at the front of the block is given away.
            int front = candies[start + k - 1];
            kept[front]--;
            int remaining = kept[front];
            if (remaining == 0) distinct--;
            best = max(best, distinct);
        }
        return best;
    }
};
