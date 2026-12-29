#include <algorithm>
#include <numeric>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long countDistinctPermutations(string s) {
        vector<int> order(s.size());
        iota(order.begin(), order.end(), 0);
        unordered_set<string> found;
        do {  // an ordering of the positions, so equal letters stay apart
            string word;
            for (int i : order) word += s[i];
            found.insert(word);
        } while (next_permutation(order.begin(), order.end()));
        return found.size();
    }
};
