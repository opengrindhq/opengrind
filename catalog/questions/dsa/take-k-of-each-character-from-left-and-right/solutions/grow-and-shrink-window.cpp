#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int takeCharacters(string s, int k) {
        int n = (int)s.size();
        vector<int> total(3, 0);
        for (char ch : s) total[ch - 'a']++;
        if (total[0] < k || total[1] < k || total[2] < k) return -1;
        vector<int> allowed = {total[0] - k, total[1] - k, total[2] - k};
        vector<int> counts(3, 0);
        int left = 0, widest = 0;
        for (int right = 0; right < n; right++) {
            int i = s[right] - 'a';
            counts[i]++;
            // The untaken middle may not hold more than total - k of any letter.
            while (counts[i] > allowed[i]) {
                counts[s[left] - 'a']--;
                left++;
            }
            widest = max(widest, right - left + 1);
        }
        return n - widest;
    }
};
