#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestCover(vector<string>& words, vector<string>& required) {
        unordered_map<string, int> counts;
        int covered = 0, left = 0, best = -1;
        int n = words.size();
        unordered_set<string> need(required.begin(), required.end());
        for (int right = 0; right < n; right++) {
            const string& word = words[right];
            if (need.count(word) && ++counts[word] == 1) covered++;
            int length = right - left + 1;
            while (covered == (int)need.size()) {
                if (best == -1 || length < best) best = length;
                const string& out = words[left];
                if (need.count(out) && --counts[out] == 0) covered--;
                left++;
                length--;
            }
        }
        return best;
    }
};
