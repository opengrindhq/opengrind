#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestEquivalentString(string s1, string s2, string baseStr) {
        // Link the two letters of every pair, then search outward from each letter.
        vector<vector<int>> graph(26);
        for (size_t i = 0; i < s1.size(); i++) {
            int a = s1[i] - 'a', b = s2[i] - 'a';
            graph[a].push_back(b);
            graph[b].push_back(a);
        }
        vector<int> smallest(26);
        for (int c = 0; c < 26; c++) {
            vector<bool> seen(26, false);
            seen[c] = true;
            vector<int> stack = {c};
            while (!stack.empty()) {
                int x = stack.back();
                stack.pop_back();
                for (int y : graph[x]) {
                    if (!seen[y]) {
                        int found = y;  // a letter this search had not reached before
                        seen[found] = true;
                        stack.push_back(found);
                    }
                }
            }
            smallest[c] = find(seen.begin(), seen.end(), true) - seen.begin();
        }
        string out = baseStr;
        for (char& c : out) c = 'a' + smallest[c - 'a'];
        return out;
    }
};
