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
                int need = arr[j] - arr[i];  // the only value that can come before arr[i], arr[j]
                auto found = position.find(need);
                if (found != position.end() && found->second < i) {
                    int k = found->second;
                    int before = length[k][i];
                    length[i][j] = before + 1;
                    best = max(best, length[i][j]);
                }
            }
        }
        return best >= 3 ? best : 0;
    }
};
