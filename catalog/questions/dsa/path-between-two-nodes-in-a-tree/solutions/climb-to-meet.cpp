#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathBetween(vector<int>& parent, int n1, int n2) {
        int depth1 = 0, depth2 = 0;
        for (int x = n1; parent[x] != -1; x = parent[x]) depth1++;
        for (int y = n2; parent[y] != -1; y = parent[y]) depth2++;
        int a = n1, b = n2;
        vector<int> left, right;
        while (depth1 > depth2) { left.push_back(a); a = parent[a]; depth1--; }
        while (depth2 > depth1) { right.push_back(b); b = parent[b]; depth2--; }
        while (a != b) { left.push_back(a); right.push_back(b); a = parent[a]; b = parent[b]; }
        left.push_back(a);
        reverse(right.begin(), right.end());
        left.insert(left.end(), right.begin(), right.end());
        return left;
    }
};
