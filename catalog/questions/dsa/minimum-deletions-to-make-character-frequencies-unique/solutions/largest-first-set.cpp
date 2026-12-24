#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minDeletions(string s) {
        vector<int> counts(26, 0);
        for (char c : s) {
            counts[c - 'a']++;
        }
        sort(counts.rbegin(), counts.rend());
        unordered_set<int> taken;
        int deletions = 0;
        for (int before : counts) {
            int count = before;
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
