#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    struct Node {
        unordered_map<int, int> next;  // step key -> index of the child in the pool
        long long ends = 0;            // earlier words that stop at this node
    };

public:
    long long countPrefixSuffixPairs(vector<string>& words) {
        vector<Node> pool(1);  // pool[0] is the root
        long long total = 0;
        for (const string& word : words) {
            int n = word.size(), cur = 0;
            for (int k = 0; k < n; k++) {
                int key = (unsigned char)word[k] * 256 + (unsigned char)word[n - 1 - k];
                auto it = pool[cur].next.find(key);
                int child;
                if (it == pool[cur].next.end()) {
                    child = (int)pool.size();
                    pool.push_back(Node());
                    pool[cur].next[key] = child;
                } else {
                    child = it->second;
                }
                cur = child;
                total += pool[cur].ends;
            }
            pool[cur].ends++;
        }
        return total;
    }
};
