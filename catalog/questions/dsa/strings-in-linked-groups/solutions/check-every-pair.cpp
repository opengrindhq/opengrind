#include <algorithm>
#include <map>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<int> parent;

    int find(int x) {
        while (parent[x] != x) x = parent[x];
        return x;
    }

public:
    vector<int> groupStrings(vector<string>& words) {
        int n = words.size();
        vector<int> sets(n, 0);  // bit b is on when the word has letter b
        for (int i = 0; i < n; i++)
            for (char ch : words[i]) sets[i] |= 1 << (ch - 'a');
        parent.resize(n);
        iota(parent.begin(), parent.end(), 0);
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int diff = __builtin_popcount(sets[i] ^ sets[j]);  // letters that only one of the two sets has
                bool sameSize = words[i].size() == words[j].size();
                bool linked = diff <= 1 || (diff == 2 && sameSize);
                if (linked) {
                    int rootI = find(i);
                    int rootJ = find(j);
                    parent[rootI] = rootJ;
                }
            }
        }
        map<int, int> sizes;
        for (int i = 0; i < n; i++) sizes[find(i)]++;
        int largest = 0;
        for (auto& entry : sizes) largest = max(largest, entry.second);
        return {(int)sizes.size(), largest};
    }
};
