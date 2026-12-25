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
            char letter = s[right];
            int i = letter - 'a';
            counts[i]++;
            // The untaken middle may not hold more than total - k of any letter.
            while (counts[i] > allowed[i]) {
                char dropped = s[left];
                counts[dropped - 'a']--;
                left++;
            }
            int length = right - left + 1;
            widest = max(widest, length);
        }
        return n - widest;
    }
};
