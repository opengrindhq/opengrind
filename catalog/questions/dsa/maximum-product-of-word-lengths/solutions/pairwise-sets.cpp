#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<string>& words) {
        int best = 0;
        int n = words.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                unordered_set<char> left(words[i].begin(), words[i].end());
                unordered_set<char> right(words[j].begin(), words[j].end());
                unordered_set<char> shared;
                for (char ch : left) {
                    if (right.count(ch)) {
                        shared.insert(ch);
                    }
                }
                if (shared.empty()) {
                    int score = (int)(words[i].size() * words[j].size());
                    best = max(best, score);
                }
            }
        }
        return best;
    }
};
