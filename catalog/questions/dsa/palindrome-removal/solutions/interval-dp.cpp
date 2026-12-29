#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& arr) {
        int n = arr.size();
        const int INF = 1000000000;
        // fewest[i][j]: the fewest moves that clear places i to j. An empty stretch has i = j + 1, and stays 0.
        vector<vector<int>> fewest(n + 1, vector<int>(n, 0));
        // inside[i][j]: moves made between i and j, so that what stays there is a palindrome or nothing.
        vector<vector<int>> inside(n, vector<int>(n, 0));
        // kept[i][j]: place i stays, alone or with a mate. Moves that take out the others before j.
        vector<vector<int>> kept(n, vector<int>(n, INF));
        // together[i][j]: moves that clear i to j when i and j leave in the same move.
        vector<vector<int>> together(n, vector<int>(n, INF));
        for (int length = 1; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                if (i < j) {
                    int best = fewest[i + 1][j - 1]; // nothing stays between them
                    for (int stay = i + 1; stay < j; stay++) { // the first value that stays
                        best = min(best, fewest[i + 1][stay - 1] + kept[stay][j]);
                    }
                    inside[i][j] = best;
                }
                int best = INF;
                for (int mate = i; mate < j; mate++) { // mate == i: it stays alone, in the centre
                    if (arr[mate] == arr[i]) best = min(best, inside[i][mate] + fewest[mate + 1][j - 1]);
                }
                kept[i][j] = best;
                if (i == j) together[i][j] = 1;
                else if (arr[i] == arr[j]) together[i][j] = 1 + inside[i][j];
                best = INF;
                for (int last = i; last <= j; last++) { // the last value in the first value's move
                    best = min(best, together[i][last] + fewest[last + 1][j]);
                }
                fewest[i][j] = best;
            }
        }
        return fewest[0][n - 1];
    }
};
