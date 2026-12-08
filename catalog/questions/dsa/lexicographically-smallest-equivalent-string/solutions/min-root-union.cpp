#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<int> parent;

    int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

public:
    string smallestEquivalentString(string s1, string s2, string baseStr) {
        parent.resize(26);
        for (int i = 0; i < 26; i++) parent[i] = i;
        for (size_t i = 0; i < s1.size(); i++) {
            int ra = find(s1[i] - 'a');
            int rb = find(s2[i] - 'a');
            // The smaller letter always becomes the root, so each root is the smallest letter of its group.
            if (ra < rb) parent[rb] = ra;
            else parent[ra] = rb;
        }
        string out = baseStr;
        for (char& c : out) c = 'a' + find(c - 'a');
        return out;
    }
};
