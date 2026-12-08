#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minDeletions(string s) {
        vector<int> freq(26, 0);
        for (char c : s) {
            freq[c - 'a']++;
        }
        sort(freq.rbegin(), freq.rend());
        unordered_set<int> taken;
        int deletions = 0;
        for (int count : freq) {
            while (count > 0 && taken.count(count)) {
                count--;
                deletions++;
            }
            if (count > 0) {
                taken.insert(count);
            }
        }
        return deletions;
    }
};
