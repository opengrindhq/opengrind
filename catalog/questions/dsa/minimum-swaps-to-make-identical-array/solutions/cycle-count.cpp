#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwaps(vector<int>& a, vector<int>& b) {
        int n = b.size();
        unordered_map<int, int> position;
        for (int i = 0; i < n; i++) position[a[i]] = i;
        vector<int> target(n);
        for (int i = 0; i < n; i++) target[i] = position[b[i]];
        vector<bool> visited(n, false);
        int cycles = 0;
        for (int start = 0; start < n; start++) {
            if (visited[start]) continue;
            cycles++;
            int i = start;
            while (!visited[i]) {
                visited[i] = true;
                i = target[i];
            }
        }
        return n - cycles;
    }
};
