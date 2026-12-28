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
            int n = word.size(), node = 0;
            for (int k = 0; k < n; k++) {
                char front = word[k], back = word[n - 1 - k];
                int key = front * 256 + back;
                auto it = pool[node].next.find(key);
                bool isNew = it == pool[node].next.end();
                int child;
                if (isNew) {
                    child = (int)pool.size();
                    pool.push_back(Node());
                    pool[node].next[key] = child;
                } else {
                    child = it->second;
                }
                node = child;
                // Each earlier word that stops here is both the start and the end of this word.
                long long ends = pool[node].ends;
                total += ends;
            }
            pool[node].ends++;
        }
        return total;
    }
};
