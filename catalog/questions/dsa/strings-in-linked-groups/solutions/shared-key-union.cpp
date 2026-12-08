#include <algorithm>
#include <map>
#include <numeric>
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
    vector<int> groupStrings(vector<string>& words) {
        int n = words.size();
        parent.resize(n);
        iota(parent.begin(), parent.end(), 0);
        map<int, int> owner;  // key -> the first word seen with it
        for (int i = 0; i < n; i++) {
            int mask = 0;
            for (char ch : words[i]) mask |= 1 << (ch - 'a');
            vector<int> keys = {mask};
            for (int b = 0; b < 26; b++)
                if (mask >> b & 1) keys.push_back(mask & ~(1 << b));
            for (int key : keys) {
                auto it = owner.find(key);
                if (it == owner.end()) owner[key] = i;
                else parent[find(i)] = find(it->second);
            }
        }
        map<int, int> sizes;
        for (int i = 0; i < n; i++) sizes[find(i)]++;
        int largest = 0;
        for (auto& entry : sizes) largest = max(largest, entry.second);
        return {(int)sizes.size(), largest};
    }
};
