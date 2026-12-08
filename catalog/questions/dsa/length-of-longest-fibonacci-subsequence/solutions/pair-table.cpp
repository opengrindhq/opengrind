#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int lenLongestFibSubseq(vector<int>& arr) {
        int n = (int)arr.size();
        unordered_map<int, int> position;
        for (int i = 0; i < n; i++) position[arr[i]] = i;
        // length[i][j]: the longest Fibonacci-like chain that ends with arr[i], arr[j], for i < j.
        vector<vector<int>> length(n, vector<int>(n, 2));
        int best = 0;
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < j; i++) {
                auto it = position.find(arr[j] - arr[i]);
                if (it != position.end() && it->second < i) {
                    length[i][j] = length[it->second][i] + 1;
                    best = max(best, length[i][j]);
                }
            }
        }
        return best >= 3 ? best : 0;
    }
};
