#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool equationsPossible(vector<string>& equations) {
        vector<int> parent(26);
        for (int i = 0; i < 26; i++) parent[i] = i;
        auto find = [&](int letter) {
            while (parent[letter] != letter) {
                parent[letter] = parent[parent[letter]];  // halve the path as we go
                letter = parent[letter];
            }
            return letter;
        };
        for (const string& eq : equations) {
            if (eq[1] == '=') {
                int x = eq[0] - 'a', y = eq[3] - 'a';
                int rootX = find(x), rootY = find(y);
                parent[rootX] = rootY;
            }
        }
        for (const string& eq : equations) {
            if (eq[1] == '!') {
                int x = eq[0] - 'a', y = eq[3] - 'a';
                int rootX = find(x), rootY = find(y);
                if (rootX == rootY) return false;
            }
        }
        return true;
    }
};
