#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countAlmostEqualPairs(vector<int>& nums) {
        unordered_map<int, long long> seen;
        unordered_map<int, vector<int>> holders;
        long long count = 0;
        for (int x : nums) {
            unordered_set<int> reachable = reach(x);
            unordered_set<int> earlier;
            for (int z : reachable) {
                auto it = holders.find(z);
                if (it == holders.end()) continue;
                for (int v : it->second) earlier.insert(v);
            }
            for (int v : earlier) count += seen[v];
            seen[x] += 1;
            for (int z : reachable) holders[z].push_back(x);
        }
        return (int)count;
    }

private:
    unordered_set<int> reach(int x) {
        string s = to_string(x);
        unordered_set<int> out = {x};
        for (size_t i = 0; i < s.size(); i++) {
            for (size_t j = i + 1; j < s.size(); j++) {
                string t = s;
                swap(t[i], t[j]);
                out.insert(stoi(t));
            }
        }
        return out;
    }
};
