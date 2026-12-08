#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string crackSafe(int n, int k) {
        int nodes = 1;
        for (int i = 0; i < n - 1; i++) nodes *= k;
        vector<int> nextDigit(nodes, 0);
        vector<pair<int, int>> path = {{0, -1}};
        string out;
        while (!path.empty()) {
            int v = path.back().first;
            if (nextDigit[v] < k) {
                int d = nextDigit[v]++;
                path.push_back({(v * k + d) % nodes, d});
            } else {
                int d = path.back().second;
                path.pop_back();
                if (d >= 0) out.push_back((char)('0' + d));
            }
        }
        reverse(out.begin(), out.end());
        return string(n - 1, '0') + out;
    }
};
