#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinct(vector<int>& nums, int k, int p) {
        vector<unordered_map<int, int>> trie(1);
        int count = 0;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            int node = 0;
            int divisible = 0;
            for (int end = start; end < n; end++) {
                int x = nums[end];
                if (x % p == 0) {
                    divisible++;
                    if (divisible > k) break;
                }
                auto it = trie[node].find(x);
                int child;
                if (it == trie[node].end()) {
                    child = trie.size();
                    trie.push_back(unordered_map<int, int>());
                    trie[node][x] = child;
                    count++;
                } else {
                    child = it->second;
                }
                node = child;
            }
        }
        return count;
    }
};
