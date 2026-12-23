#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinctSubstrings(string s) {
        // children[node][letter] is the child's number. 0 is the root, and no node's child.
        vector<array<int, 26>> children(1);
        int count = 0;
        for (size_t start = 0; start < s.size(); start++) {
            int node = 0;
            for (size_t i = start; i < s.size(); i++) {
                int ch = s[i] - 'a';
                int child = children[node][ch];
                if (child == 0) {
                    count++;  // a new node is a substring not seen before
                    child = count;
                    children.push_back({});
                    children[node][ch] = child;
                }
                node = child;
            }
        }
        return count + 1;  // the root is the empty substring
    }
};
