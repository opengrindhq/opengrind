#include <algorithm>
#include <numeric>
#include <sstream>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countSentenceAnagrams(string s) {
        const long long MOD = 1000000007LL;
        long long total = 1;
        stringstream words(s);
        string word;
        while (words >> word) {
            unordered_set<string> seen;
            vector<int> order(word.size());
            iota(order.begin(), order.end(), 0);
            do {
                string spelled;
                for (int i : order) spelled += word[i];
                seen.insert(spelled);
            } while (next_permutation(order.begin(), order.end()));
            total = total * (long long)seen.size() % MOD;
        }
        return (int)total;
    }
};
