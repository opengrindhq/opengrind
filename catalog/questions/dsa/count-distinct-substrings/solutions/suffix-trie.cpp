#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int countDistinctSubstrings(string s) {
        unordered_map<int, int> children;
        int count = 0;
        for (size_t start = 0; start < s.size(); start++) {
            int node = 0;
            for (size_t i = start; i < s.size(); i++) {
                int key = node * 26 + (s[i] - 'a');
                auto it = children.find(key);
                if (it == children.end()) {
                    children[key] = ++count;
                    node = count;
                } else {
                    node = it->second;
                }
            }
        }
        return count + 1;
    }
};
