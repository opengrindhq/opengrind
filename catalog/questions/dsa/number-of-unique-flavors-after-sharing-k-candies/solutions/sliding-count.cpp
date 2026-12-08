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
        for (int i = 0; i < k; i++) {
            if (--kept[candies[i]] == 0) distinct--;
        }
        int best = distinct;
        int n = candies.size();
        for (int start = 1; start <= n - k; start++) {
            int back = candies[start - 1];
            if (kept[back]++ == 0) distinct++;
            int front = candies[start + k - 1];
            if (--kept[front] == 0) distinct--;
            best = max(best, distinct);
        }
        return best;
    }
};
