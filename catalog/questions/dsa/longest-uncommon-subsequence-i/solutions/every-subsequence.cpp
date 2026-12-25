#include <algorithm>
#include <string>
#include <utility>

using namespace std;

class Solution {
    bool fits(const string& made, const string& other) {
        size_t k = 0;
        for (char c : other) {
            if (k < made.size() && made[k] == c) k++;
        }
        return k == made.size();
    }

public:
    int findLUSlength(string a, string b) {
        int best = -1;
        for (const auto& [word, other] : {pair<string, string>{a, b}, pair<string, string>{b, a}}) {
            // Bit i of mask says whether letter i of word is kept.
            for (long long mask = 1; mask < (1LL << word.size()); mask++) {
                string made;
                for (size_t i = 0; i < word.size(); i++) {
                    if (mask >> i & 1) made += word[i];
                }
                int size = made.size();
                bool shared = fits(made, other);
                if (!shared) best = max(best, size);
            }
        }
        return best;
    }
};
