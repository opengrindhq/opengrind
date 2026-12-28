#include <algorithm>
#include <cstdlib>
#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

static bool assignFrom(size_t i, long long total, const vector<long long>& coef,
                       const vector<long long>& bound, const vector<bool>& leading, vector<bool>& used) {
    long long reach = bound[i];
    if (i == coef.size()) return total == 0;
    if (llabs(total) > reach) return false;
    for (int digit = 0; digit < 10; digit++) {
        if (used[digit] || (digit == 0 && leading[i])) continue;
        used[digit] = true;
        long long add = coef[i] * digit;
        if (assignFrom(i + 1, total + add, coef, bound, leading, used)) return true;
        used[digit] = false;
    }
    return false;
}

class Solution {
public:
    bool isSolvable(vector<string>& words, string result) {
        map<char, long long> weight;
        set<char> leadingLetters;
        for (const string& word : words) {
            if (word.size() > 1) leadingLetters.insert(word[0]);
            long long place = 1;
            for (int k = (int)word.size() - 1; k >= 0; k--) {
                weight[word[k]] += place;
                place *= 10;
            }
        }
        if (result.size() > 1) leadingLetters.insert(result[0]);
        long long unit = 1;
        for (int k = (int)result.size() - 1; k >= 0; k--) {
            weight[result[k]] -= unit;
            unit *= 10;
        }
        vector<char> letters;
        for (const auto& entry : weight) letters.push_back(entry.first);
        sort(letters.begin(), letters.end(),
             [&](char a, char b) { return llabs(weight[a]) > llabs(weight[b]); });
        if (letters.size() > 10) return false;
        vector<long long> coef, size;
        vector<bool> leading;
        for (char ch : letters) {
            coef.push_back(weight[ch]);
            size.push_back(llabs(weight[ch]));
            leading.push_back(leadingLetters.count(ch) > 0);
        }
        vector<long long> bound(letters.size() + 1, 0);
        for (int i = (int)letters.size() - 1; i >= 0; i--) bound[i] = bound[i + 1] + 9 * size[i];
        vector<bool> used(10, false);
        return assignFrom(0, 0, coef, bound, leading, used);
    }
};
