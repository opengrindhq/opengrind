#include <string>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    static int findRoot(vector<int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    string smallestStringWithSwaps(string s, vector<vector<int>>& pairs) {
        int n = s.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        for (auto& p : pairs) {
            int a = p[0], b = p[1];
            int ra = findRoot(parent, a), rb = findRoot(parent, b);
            if (ra != rb) parent[ra] = rb;
        }
        vector<vector<int>> groups(n);
        for (int i = 0; i < n; i++) groups[findRoot(parent, i)].push_back(i);
        string out = s;
        for (auto& positions : groups) {
            if (positions.empty()) continue;
            string letters;
            for (int i : positions) letters += s[i];
            sort(letters.begin(), letters.end());
            for (size_t k = 0; k < positions.size(); k++) out[positions[k]] = letters[k];
        }
        return out;
    }
};
